using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SICAS.Web.Models.Entities
{
    public class PecaCotacao
    {
        [Key]
        public int Id { get; set; }

        public int SinistroId { get; set; }
        public Sinistro? Sinistro { get; set; }

        [Required, MaxLength(150)]
        public string Descricao { get; set; } = string.Empty;

        public int Quantidade { get; set; } = 1;

        // Concorrência obrigatória de 3 cotações
        public string? Fornecedor1Nome { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Fornecedor1Valor { get; set; }

        public string? Fornecedor2Nome { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Fornecedor2Valor { get; set; }

        public string? Fornecedor3Nome { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Fornecedor3Valor { get; set; }

        // Cálculo da opção mais barata
        [Column(TypeName = "decimal(18,2)")]
        public decimal MenorValor { get; set; }

        public string? FornecedorVencedor { get; set; }
    }
}
