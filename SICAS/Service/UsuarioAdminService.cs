using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SICAS.Data;

namespace SICAS.Web.Service
{
    public class UsuarioAdminService(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    : IUsuarioAdminService
    {
        public async Task<List<UsuarioDTO>> ObterTodosUsuariosAsync()
        {
            var users = await userManager.Users.ToListAsync();
            var lista = new List<UsuarioDTO>();

            foreach (var user in users)
            {
                var roles = await userManager.GetRolesAsync(user);
                lista.Add(new UsuarioDTO
                {
                    Id = user.Id,
                    Email = user.Email ?? string.Empty,
                    Roles = roles.ToList()
                });
            }
            return lista;
        }

        public async Task<(bool Sucesso, string ErrorMessage)> CriarUsuarioAsync(string email, string senha, string role)
        {
            var user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
            var resultado = await userManager.CreateAsync(user, senha);

            if (!resultado.Succeeded)
                return (false, string.Join(", ", resultado.Errors.Select(e => e.Description)));

            if (!string.IsNullOrWhiteSpace(role) && await roleManager.RoleExistsAsync(role))
            {
                await userManager.AddToRoleAsync(user, role);
            }

            return (true, string.Empty);
        }
        public async Task AtualizarRoleAsync(string userId, string novaRole)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user is null) return;

            var rolesAtuais = await userManager.GetRolesAsync(user);
            await userManager.RemoveFromRolesAsync(user, rolesAtuais);

            if (await roleManager.RoleExistsAsync(novaRole))
            {
                await userManager.AddToRoleAsync(user, novaRole);
            }
        }
    }
}
