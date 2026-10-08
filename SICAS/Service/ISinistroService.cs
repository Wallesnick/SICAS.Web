using Microsoft.AspNetCore.Components.Forms;
using SICAS.Web.Models.Entities;

namespace SICAS.Web.Service
{
    public interface ISinistroService
    {
        Task<List<Sinistro>> ObterTodosAsync();
        Task<Sinistro?> ObterPorIdAsync(int id);
        Task CriarAsync(Sinistro sinistro);
        Task AtualizarAsync(Sinistro sinistro);
        Task AprovarMaoDeObraAsync(int sinistroId, string usuario);
        Task AprovarCompraPecasAsync(int sinistroId, string usuario);
        Task RecusarProcessoAsync(int sinistroId, string motivo, string usuario);
        Task<AnexoSinistro> AdicionarAnexoAsync(int sinistroId, IBrowserFile arquivo, string tipoArquivo, string usuario);
        Task<bool> RemoverAnexoAsync(int anexoId, string usuario, bool isAdmin);
    }
}
