using System.Windows;
using System.Windows.Input;
using Boleteria.Application.Interfaces.Services;
using Boleteria.Presentation.ViewModels;

namespace Boleteria.Presentation.Views.Main
{
    public partial class LoginWindow : Window
    {
        public LoginWindow(IAuthService authService)
        {
            InitializeComponent();

            var vm = new LoginViewModel(authService);
            vm.LoginSuccess += OnLoginSuccess;

            DataContext = vm;
            // Enter para iniciar sesión
            KeyDown += (s, e) =>
            {
                if (e.Key == Key.Enter && DataContext is LoginViewModel login)
                    login.LoginCommand.Execute(null);
            };
        }

        // Solo para mover ventana (UI puro, permitido en MVVM)
        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        // Solo porque PasswordBox no permite binding directo
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
                vm.Password = ((System.Windows.Controls.PasswordBox)sender).Password;
        }
    

        private void OnLoginSuccess()
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }

    }
}