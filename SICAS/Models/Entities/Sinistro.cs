using SICAS.Web.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SICAS.Web.Models.Entities
{
    public class Sinistro
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(20)]
        public string NumeroProcesso { get; set; } = string.Empty;

        [Required, MaxLength(10)]
        public string Placa { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string ModeloVeiculo { get; set; } = string.Empty;

        [MaxLength(150)]
        public string NomeEnvolvido { get; set; } = string.Empty;

        [MaxLength(150)]
        public string OficinaNome { get; set; } = string.Empty;

        public DateTime DataAbertura { get; set; } = DateTime.UtcNow;

        public StatusSinistro Status { get; set; } = StatusSinistro.TriagemPendente;
        public TipoFornecimento TipoFornecimento { get; set; } = TipoFornecimento.Padrao;

        // Etapa Mão de Obra
        [Column(TypeName = "decimal(18,2)")]
        public decimal ValorMaoDeObra { get; set; }
        public bool MaoDeObraAprovada { get; set; }
        public DateTime? DataAprovacaoMO { get; set; }
        public string? AprovadoPorMO { get; set; }

        // Etapa Peças
        [Column(TypeName = "decimal(18,2)")]
        public decimal ValorTotalPecasAprovadas { get; set; }
        public bool PecasAprovadas { get; set; }
        public DateTime? DataAprovacaoPecas { get; set; }
        public string? AprovadoPorPecas { get; set; }

        // Justificativas em caso de recusa
        public string? MotivoRecusa { get; set; }

        // Relacionamentos
        public List<PecaCotacao> Pecas { get; set; } = new();
        public List<AnexoSinistro> Anexos { get; set; } = new();
    }
}
