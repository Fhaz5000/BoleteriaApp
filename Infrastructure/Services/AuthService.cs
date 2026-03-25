using Boleteria.Core.Models;
using Boleteria.Infrastructure.Helpers;
using Boleteria.Application.Interfaces.Services;
using Boleteria.Application.Interfaces.Repositories;

namespace Boleteria.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _usuarioRepo;

        public AuthService(IUsuarioRepository usuarioRepo)
        {
            _usuarioRepo = usuarioRepo;
        }

        public Usuario Login(string username, string password)
        {
            if (!NetworkHelper.HayInternet())
                return null;

            var user = _usuarioRepo.GetByUsername(username);

            if (user == null)
                return null;

            if (!PasswordHelper.Verify(password, user.PasswordHash))
                return null;

            return user;
        }
    }
}
