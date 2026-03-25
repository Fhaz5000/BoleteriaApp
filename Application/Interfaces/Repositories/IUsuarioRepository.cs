using Boleteria.Core.Models;

namespace Boleteria.Application.Interfaces.Repositories
{
    public interface IUsuarioRepository
    {
        Usuario GetByUsername(string username);
        void Insert(Usuario usuario);
    }
}
