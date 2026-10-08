namespace SICAS.Web.Service
{
    public class UsuarioDTO
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new();
    }

    public interface IUsuarioAdminService 
    {
        Task<List<UsuarioDTO>> ObterTodosUsuariosAsync();
        Task<(bool Sucesso, string ErrorMessage)> CriarUsuarioAsync(string email, string senha, string role);
        Task AtualizarRoleAsync(string userId, string novaRole);
    }
}
