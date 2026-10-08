using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SICAS.Web.Models.Entities;

namespace SICAS.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Sinistro> Sinistros => Set<Sinistro>();
        public DbSet<PecaCotacao> PecasCotacoes => Set<PecaCotacao>();
        public DbSet<AnexoSinistro> AnexosSinistros => Set<AnexoSinistro>();
    }
}
