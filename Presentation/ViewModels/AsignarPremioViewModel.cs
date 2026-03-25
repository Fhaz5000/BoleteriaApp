using Boleteria.Application.Interfaces.Services;
using Boleteria.Core.Models;
using Boleteria.Presentation.Commands;
using System.Windows;
using System.Windows.Input;

namespace Boleteria.Presentation.ViewModels
{
    public class AsignarPremioViewModel : BaseViewModel
    {
        private readonly IPremioService _premioService;
        private readonly Boleta _boleta;

        // =============================
        // PROPIEDADES
        // =============================

        public string TituloBoleta =>
            $"Boleta: {_boleta.NumerosTexto} — {_boleta.Nombre ?? "Sin comprador"}";

        // Nuevo premio
        private string _nuevoNombre = string.Empty;
        public string NuevoNombre
        {
            get => _nuevoNombre;
            set => SetProperty(ref _nuevoNombre, value);
        }

        private string _nuevaDescripcion = string.Empty;
        public string NuevaDescripcion
        {
            get => _nuevaDescripcion;
            set => SetProperty(ref _nuevaDescripcion, value);
        }

        private decimal _nuevoValor;
        public decimal NuevoValor
        {
            get => _nuevoValor;
            set => SetProperty(ref _nuevoValor, value);
        }

        // =============================
        // COMMANDS
        // =============================

        public ICommand CrearPremioCommand { get; }
        public ICommand CancelarCommand { get; }

        public event Action? Cerrar;

        // =============================
        // CONSTRUCTOR
        // =============================

        public AsignarPremioViewModel(
            Boleta boleta,
            IPremioService premioService)
        {
            _boleta = boleta;
            _premioService = premioService;

            CrearPremioCommand = new RelayCommand(async _ => await CrearPremio());
            CancelarCommand = new RelayCommand(_ => Cerrar?.Invoke());
        }

        // =============================
        // CREAR PREMIO EMBEBIDO
        // =============================

        private async Task CrearPremio()
        {
            if (string.IsNullOrWhiteSpace(NuevoNombre))
            {
                MessageBox.Show("El nombre del premio es obligatorio.",
                    "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var premio = new PremioEmbebido
                {
                    Nombre = NuevoNombre.Trim(),
                    Descripcion = NuevaDescripcion.Trim(),
                    ValorComercial = NuevoValor
                };

                await _premioService.CrearPremioAsync(_boleta.Id, premio);

                MessageBox.Show(
                    $"Premio '{premio.Nombre}' asignado a {_boleta.Nombre ?? "la boleta"}.",
                    "Premio Asignado", MessageBoxButton.OK, MessageBoxImage.Information);

                Cerrar?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}