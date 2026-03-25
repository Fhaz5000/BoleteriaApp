using Boleteria.Application.Interfaces.Services;
using Boleteria.Presentation.Commands;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Boleteria.Presentation.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly IAuthService _authService;

        public event Action? LoginSuccess;
        public event PropertyChangedEventHandler PropertyChanged;

        public ICommand LoginCommand { get; }
        public ICommand MinimizeCommand { get; }
        public ICommand CloseCommand { get; }

        public LoginViewModel(IAuthService authService)
        {
            _authService = authService;

            LoginCommand = new RelayCommand(async () => await Login());

            MinimizeCommand = new RelayCommand(() =>
               System.Windows.Application.Current.MainWindow.WindowState = WindowState.Minimized);

            CloseCommand = new RelayCommand(() =>
               System.Windows.Application.Current.Shutdown());
        }

        #region Propiedades

        private string _usuario = string.Empty;
        public string Usuario
        {
            get => _usuario;
            set
            {
                _usuario = value ?? string.Empty;
                Password = string.Empty;
                ;
                OnPropertyChanged();
            }
        }

        private string _password = string.Empty;
        public string Password
        {
            get => _password;
            set
            {
                _password = value ?? string.Empty;
                OnPropertyChanged();
            }
        }

        private string _mensaje = string.Empty;
        public string Mensaje
        {
            get => _mensaje;
            set
            {
                _mensaje = value ?? string.Empty;
                OnPropertyChanged();
            }
        }

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsNotLoading));
            }
        }

        public bool IsNotLoading => !IsLoading;

        #endregion

        #region Métodos

        private async Task Login()
        {
            Mensaje = string.Empty;

            if (string.IsNullOrWhiteSpace(Usuario))
            {
                Mensaje = "Ingrese usuario";
                return;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                Mensaje = "Ingrese contraseña";
                return;
            }

            IsLoading = true;

            try
            {
                var user = await Task.Run(() =>
                    _authService.Login(Usuario.Trim(), Password)
                );

                if (user != null)
                {
                    LoginSuccess?.Invoke();
                }
                else
                {
                    Mensaje = "Usuario o contraseña incorrectos";
                }
            }
            catch (Exception)
            {
                Mensaje = "Error al iniciar sesión";
            }
            finally
            {
                IsLoading = false;
            }
        }

        #endregion

        #region NotifyPropertyChanged

        private void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        #endregion
    }
}
