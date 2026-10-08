using System.ComponentModel.DataAnnotations;

namespace SICAS.Web.Models.Entities
{
    public class AnexoSinistro
    {
        [Key]
        public int Id { get; set; }

        public int SinistroId { get; set; }
        public Sinistro? Sinistro { get; set; }

        [Required, MaxLength(255)]
        public string NomeArquivo { get; set; } = string.Empty;

        [Required, MaxLength(500)]
        public string UrlAcesso { get; set; } = string.Empty;

        [MaxLength(150)]
        public string TipoArquivo { get; set; } = "Foto"; // Foto, LaudoPDF, OrcamentoPDF

        [MaxLength(150)]
        public string EnviadoPor { get; set; } = string.Empty;

        public DateTime DataUpload { get; set; } = DateTime.UtcNow;
    }
}
