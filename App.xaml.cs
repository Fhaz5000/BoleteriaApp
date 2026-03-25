using Boleteria.Application.Interfaces.Repositories;
using Boleteria.Application.Interfaces.Services;
using Boleteria.Application.Services;
using Boleteria.Infrastructure.Repositories;
using Boleteria.Infrastructure.Services;
using Boleteria.Presentation.Views.Main;
using System.Windows;

namespace Boleteria
{
    public partial class App : System.Windows.Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            IUsuarioRepository usuarioRepo = new UsuarioRepository();
            IAuthService authService = new AuthService(usuarioRepo);
            var login = new LoginWindow(authService);
            login.Show();
        }
    }
}