using Microsoft.AspNetCore.Components.Forms;
using Microsoft.EntityFrameworkCore;
using SICAS.Data;
using SICAS.Web.Models.Entities;
using SICAS.Web.Models.Enums;

namespace SICAS.Web.Service
{
    public class SinistroService : ISinistroService
    {
        private readonly ApplicationDbContext context;
        private readonly IWebHostEnvironment env;

        public SinistroService(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            this.context = context;
            this.env = webHostEnvironment;
        }

        public async Task<List<Sinistro>> ObterTodosAsync() =>
            await context.Sinistros.Include(s => s.Pecas).OrderByDescending(s => s.DataAbertura).ToListAsync();


        public async Task<Sinistro?> ObterPorIdAsync(int id) =>
            await context.Sinistros.Include(s => s.Pecas).Include(s => s.Anexos).FirstOrDefaultAsync(s => s.Id == id);

        public async Task CriarAsync(Sinistro sinistro)
        {
            context.Sinistros.Add(sinistro);
            await context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Sinistro sinistro)
        {
            context.Sinistros.Update(sinistro);
            await context.SaveChangesAsync();
        }

        public async Task AprovarMaoDeObraAsync(int sinistroId, string usuario)
        {
            var sinistro = await context.Sinistros.FindAsync(sinistroId);
            if (sinistro is null) return;

            sinistro.MaoDeObraAprovada = true;
            sinistro.DataAprovacaoMO = DateTime.UtcNow;
            sinistro.AprovadoPorMO = usuario;

            // Se for pacote fechado pula direto para autorização final
            if (sinistro.TipoFornecimento == TipoFornecimento.PacoteFechado)
                sinistro.Status = StatusSinistro.AutorizadoEmReparo;
            else
                sinistro.Status = StatusSinistro.CotacaoPecas;

            await context.SaveChangesAsync();
        }

        public async Task AprovarCompraPecasAsync(int sinistroId, string usuario)
        {
            var sinistro = await context.Sinistros.FindAsync(sinistroId);
            if (sinistro is null) return;

            sinistro.PecasAprovadas = true;
            sinistro.DataAprovacaoPecas = DateTime.UtcNow;
            sinistro.AprovadoPorPecas = usuario;
            sinistro.ValorTotalPecasAprovadas = sinistro.Pecas.Sum(p => p.MenorValor);
            sinistro.Status = StatusSinistro.AutorizadoEmReparo;

            await context.SaveChangesAsync();
        }

        private static int id(int sinistroId) => sinistroId;

        public async Task RecusarProcessoAsync(int sinistroId, string motivo, string usuario)
        {
            var sinistro = await context.Sinistros.FindAsync(sinistroId);
            if (sinistro is null) return;

            sinistro.Status = StatusSinistro.Recusado;
            sinistro.MotivoRecusa = $"{usuario} em {DateTime.UtcNow:dd/MM/yyyy HH:mm}: {motivo}";
            await context.SaveChangesAsync();
        }

        public async Task<AnexoSinistro> AdicionarAnexoAsync(int sinistroId, IBrowserFile arquivo, string tipoArquivo, string usuario)
        {
            var sinistro = await context.Sinistros.FindAsync(sinistroId);
            if (sinistro is null) throw new Exception("Sinistro não encontrado.");

            if ((tipoArquivo == "Foto" || tipoArquivo == "LaudoPDF") && sinistro.MaoDeObraAprovada)
                throw new InvalidOperationException("Não é possível adicionar anexar laudos ou fotos após aprovação da mão de obra.");
            else if (tipoArquivo == "OrcamentoPDF" && sinistro.PecasAprovadas)
                throw new InvalidOperationException("Não é possível adicionar anexar orçamentos após aprovação das peças.");

            // Criar pasta no disco: wwwroot/uploads/{sinistroId}
            var pastaDestino = Path.Combine(env.WebRootPath, "uploads", sinistroId.ToString());
            if (!Directory.Exists(pastaDestino))
                Directory.CreateDirectory(pastaDestino);

            var extensao = Path.GetExtension(arquivo.Name);
            var nomeUnico = $"{Guid.NewGuid()}{extensao}";
            var caminhoFisico = Path.Combine(pastaDestino, nomeUnico);

            // Upload do arquivo (limite de 15MB por arquivo)
            await using var streamDestino = new FileStream(caminhoFisico, FileMode.Create);
            await arquivo.OpenReadStream(maxAllowedSize: 15 * 1024 * 1024).CopyToAsync(streamDestino);

            var anexo = new AnexoSinistro
            {
                SinistroId = sinistroId,
                NomeArquivo = arquivo.Name,
                UrlAcesso = $"/uploads/{sinistroId}/{nomeUnico}",
                TipoArquivo = tipoArquivo,
                EnviadoPor = usuario,
                DataUpload = DateTime.UtcNow
            };

            context.AnexosSinistros.Add(anexo);
            await context.SaveChangesAsync();

            return anexo;
        }

        public async Task<bool> RemoverAnexoAsync(int anexoId, string usuario, bool isAdmin)
        {
            var anexo = await context.AnexosSinistros.Include(a => a.Sinistro).FirstOrDefaultAsync(a => a.Id == anexoId);
            if (anexo is null) return false;

            // Se já foi aprovado e não for Admin, bloqueia exclusão
            if (!isAdmin)
            {
                if ((anexo.TipoArquivo == "Foto" || anexo.TipoArquivo == "LaudoPDF") && anexo.Sinistro!.MaoDeObraAprovada)
                {
                    throw new InvalidOperationException("Não é possível remover fotos ou laudos após aprovação da mão de obra.\nVocê não possui permissão para realizar esta ação.");
                    return false;
                }

                if (anexo.TipoArquivo == "OrcamentoPeca" && anexo.Sinistro!.PecasAprovadas)
                {
                    throw new InvalidOperationException("Não é possível remover orçamentos de peças após aprovação.\nVocê não possui permissão para realizar esta ação.");
                    return false;
                }
            }

            // Remove do disco físico
            var caminhoFisico = Path.Combine(env.WebRootPath, anexo.UrlAcesso.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(caminhoFisico))
                File.Delete(caminhoFisico);

            context.AnexosSinistros.Remove(anexo);
            await context.SaveChangesAsync();
            return true;
        }
    }
}

