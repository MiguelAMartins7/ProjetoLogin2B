using ProjetoLogin2B.Models;

namespace ProjetoLogin2B.Repositories
{
    public interface IUsuarioRepositorio
    {
        Task<bool> Cadastrar(UsuarioModel usuario, string Senha);

        Task<UsuarioModel> BuscarEmail(string email);
    }
}
