using Boleteria.Application.Interfaces.Services;
using Boleteria.Core.Models;
using Boleteria.Presentation.Commands;
using Boleteria.Presentation.Views.Main;
using Boleteria.Presentation.Views.Premios;
using Boleteria.Presentation.Views.Sorteos;
using Boleteria.ViewModels;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace Boleteria.Presentation.ViewModels
{
    public class BoleteriaViewModel : BaseViewModel
    {
        // =============================
        // CAMPOS PRIVADOS
        // =============================

        private readonly IBoleteriaService _boletaService;
        private readonly IPdfService _pdfService;
        private readonly IPremioService _premioService;

        // =============================
        // PROPIEDADES
        // =============================

        public Sorteo Sorteo { get; }

        private ObservableCollection<Boleta> _listaBoletas;
        public ObservableCollection<Boleta> ListaBoletas
        {
            get => _listaBoletas;
            set
            {
                SetProperty(ref _listaBoletas, value);
                ConfigurarFiltro();
            }
        }

        private ICollectionView _listaBoletasFiltradas;
        public ICollectionView ListaBoletasFiltradas
        {
            get => _listaBoletasFiltradas;
            set => SetProperty(ref _listaBoletasFiltradas, value);
        }

        private Boleta _boletaSeleccionada;
        public Boleta BoletaSeleccionada
        {
            get => _boletaSeleccionada;
            set => SetProperty(ref _boletaSeleccionada, value);
        }

        public List<string> EstadosFiltro { get; } = new List<string>
        {
            "Todos",
            nameof(BoletaEstado.Disponible),
            nameof(BoletaEstado.Reservada),
            nameof(BoletaEstado.Vendida),
            nameof(BoletaEstado.Anulada),
            nameof(BoletaEstado.Validada),
            nameof(BoletaEstado.Ganadora)
        };

        private string _filtroEstadoSeleccionado = "Todos";
        public string FiltroEstadoSeleccionado
        {
            get => _filtroEstadoSeleccionado;
            set
            {
                SetProperty(ref _filtroEstadoSeleccionado, value);
                ListaBoletasFiltradas?.Refresh();
                OnPropertyChanged(nameof(ContadorTexto));
            }
        }

        public string ContadorTexto =>
            $"{ListaBoletasFiltradas?.Cast<Boleta>().Count() ?? 0} boletas";

        // =============================
        // COMMANDS
        // =============================

        public ICommand GenerarBoletasCommand { get; }
        public ICommand RegresarCommand { get; }
        public ICommand RecargarCommand { get; }
        public ICommand GenerarPdfCommand { get; }
        public ICommand VerDetalleCommand { get; }
        public ICommand AsignarPremioCommand { get; }

        // =============================
        // CONSTRUCTOR
        // =============================

        public BoleteriaViewModel(
            Sorteo sorteo,
            IBoleteriaService boletaService,
            IPdfService pdfService,
            IPremioService premioService)
        {
            Sorteo = sorteo;
            _boletaService = boletaService;
            _pdfService = pdfService;
            _premioService = premioService;

            ListaBoletas = new ObservableCollection<Boleta>();

            GenerarBoletasCommand = new RelayCommand(async _ => await GenerarBoletas());
            RecargarCommand = new RelayCommand(async _ => await CargarBoletas());
            RegresarCommand = new RelayCommand(_ => Regresar());
            GenerarPdfCommand = new RelayCommand(_ => GenerarPdf());
            VerDetalleCommand = new RelayCommand(b => VerDetalle(b as Boleta));
            AsignarPremioCommand = new RelayCommand(b => AsignarPremio(b as Boleta));

            _ = CargarBoletas();
        }

        // =============================
        // FILTRO
        // =============================

        private void ConfigurarFiltro()
        {
            var vista = CollectionViewSource.GetDefaultView(ListaBoletas);
            vista.Filter = obj =>
            {
                if (obj is not Boleta b) return false;
                if (FiltroEstadoSeleccionado == "Todos") return true;
                return b.Estado.ToString() == FiltroEstadoSeleccionado;
            };

            ListaBoletasFiltradas = vista;
            OnPropertyChanged(nameof(ContadorTexto));
        }

        // =============================
        // CARGAR BOLETAS
        // =============================

        private async Task CargarBoletas()
        {
            try
            {
                var boletas = await _boletaService
                    .ObtenerBoletasPorSorteoAsync(Sorteo._Id);

                ListaBoletas.Clear();
                foreach (var b in boletas)
                    ListaBoletas.Add(b);

                ListaBoletasFiltradas?.Refresh();
                OnPropertyChanged(nameof(ContadorTexto));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error cargando boletas",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // =============================
        // VER DETALLE
        // =============================

        private void VerDetalle(Boleta boleta)
        {
            if (boleta == null) return;

            var numeros = string.Join(", ",
                boleta.Numeros?.Select(n => n.Numero) ?? Enumerable.Empty<string>());

            var premioInfo = boleta.Premio != null
                ? $"""
          ──────────────────────────
          PREMIO ASIGNADO
          Nombre:         {boleta.Premio.Nombre}
          Descripción:    {boleta.Premio.Descripcion}
          Valor:          {boleta.Premio.ValorComercial:C0}
          """
                : $"""
          ──────────────────────────
          Premio:         Sin premio asignado
          """;

            var mensaje = $"""
        ══════════════════════════
                 DETALLE BOLETA
        ══════════════════════════
        Números:        {numeros}
        Estado:         {boleta.Estado}
        Precio:         {boleta.Precio:C0}
        ──────────────────────────
        Comprador:      {boleta.Nombre ?? "Sin asignar"}
        Identificación: {boleta.Identificacion ?? "Sin asignar"}
        ──────────────────────────
        Fecha creación: {boleta.FechaCreacion:dd/MM/yyyy HH:mm}
        Fecha venta:    {(boleta.FechaVenta.HasValue
                                    ? boleta.FechaVenta.Value.ToString("dd/MM/yyyy HH:mm")
                                    : "Sin venta")}
        {premioInfo}
        ══════════════════════════
        """;

            MessageBox.Show(mensaje, "Detalle de Boleta",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        // =============================
        // ASIGNAR PREMIO
        // =============================

        private void AsignarPremio(Boleta boleta)
        {
            if (boleta == null) return;

            var vm = new AsignarPremioViewModel(boleta, _premioService);
            var ventana = new AsignarPremioWindow(vm)
            {
                Owner = System.Windows.Application.Current.Windows
                    .OfType<MainWindow>()
                    .FirstOrDefault()
            };

            ventana.ShowDialog();

            ListaBoletasFiltradas?.Refresh();
            OnPropertyChanged(nameof(ContadorTexto));
        }

        // =============================
        // GENERAR BOLETAS
        // =============================

        private async Task GenerarBoletas()
        {
            var mainWindow = System.Windows.Application.Current.Windows
                .OfType<MainWindow>().FirstOrDefault();
            var main = mainWindow?.DataContext as MainViewModel;

            try
            {
                main.IsLoading = true;

                bool existen = await _boletaService.ExistenBoletasAsync(Sorteo._Id);

                if (existen)
                {
                    MessageBox.Show("Este sorteo ya tiene boletas generadas.");
                    return;
                }

                await _boletaService.GenerarBoletasAsync(
                    Sorteo._Id, Sorteo.Valor,
                    Sorteo.OportunidadesPorBoleta, Sorteo.CantidadCifras);

                await CargarBoletas();
                MessageBox.Show("Boletería generada correctamente.");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { main.IsLoading = false; }
        }
        // =============================
        // GENERAR PDF
        // =============================

        private async void GenerarPdf()
        {
            var mainWindow = System.Windows.Application.Current.Windows
                .OfType<MainWindow>().FirstOrDefault();
            var main = mainWindow?.DataContext as MainViewModel;

            try
            {
                if (ListaBoletas == null || !ListaBoletas.Any())
                {
                    MessageBox.Show("No hay boletas para generar PDF.");
                    return;
                }

                string carpeta = "C:\\Boletas";
                Directory.CreateDirectory(carpeta);

                string ruta = Path.Combine(carpeta,
                    $"{Sorteo.Nombre}-{DateTime.Now:yyyy-MM-dd}.pdf");

                // ✅ Si el PDF ya existe, solo abrirlo
                if (File.Exists(ruta))
                {
                    System.Diagnostics.Process.Start(
                        new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = ruta,
                            UseShellExecute = true
                        });
                    return;
                }

                main.IsLoading = true;

                var boletas = ListaBoletas.ToList();
                var sorteos = new List<Sorteo> { Sorteo };

                await Task.Run(() =>
                    _pdfService.GenerarBoletasPdfAsync(ruta, boletas, sorteos));

                MessageBox.Show("PDF generado correctamente.", "Éxito",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = ruta,
                        UseShellExecute = true
                    });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error generando PDF",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally { main.IsLoading = false; }
        }

        // =============================
        // REGRESAR
        // =============================

        private void Regresar()
        {
            try
            {
                var main = System.Windows.Application.Current.Windows
                    .OfType<MainWindow>().FirstOrDefault();

                if (main == null)
                {
                    MessageBox.Show("No se encontró MainWindow.");
                    return;
                }

                main.MainFrame.Navigate(new SorteosPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al regresar: {ex.Message}");
            }
        }
    }
}