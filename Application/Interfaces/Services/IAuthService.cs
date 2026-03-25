using Boleteria.Core.Models;

namespace Boleteria.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Usuario Login(string username, string password);
    }
}
