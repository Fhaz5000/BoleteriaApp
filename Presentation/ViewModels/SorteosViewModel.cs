using Boleteria.Application.Interfaces.Repositories;
using Boleteria.Application.Interfaces.Services;
using Boleteria.Application.Services;
using Boleteria.Core.Models;
using Boleteria.Infrastructure.Repositories;
using Boleteria.Infrastructure.Services;
using Boleteria.Presentation.Commands;
using Boleteria.Presentation.ViewModels;
using Boleteria.Presentation.Views.Main;
using Boleteria.Presentation.Views.Sorteos;
using Microsoft.Extensions.Configuration;
using MongoDB.Bson;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

public class SorteosViewModel : BaseViewModel
{
    private readonly SorteoRepository _sorteoRepository;
    private readonly TemaRepository _temaRepository;
    private readonly BoletaRepository _boletaRepository;
    private readonly PremioRepository _premioRepository;
    private readonly TemaService _temaService;
    private readonly IConfiguration _configuration;
    private bool _esEdicion;

    // =========================
    // LISTA DE SORTEOS
    // =========================
    private ObservableCollection<Sorteo> _listaSorteos;
    public ObservableCollection<Sorteo> ListaSorteos
    {
        get => _listaSorteos;
        set => SetProperty(ref _listaSorteos, value);
    }

    // =========================
    // LISTA DE TEMAS
    // =========================
    private ObservableCollection<Tema> _listaTemas;
    public ObservableCollection<Tema> ListaTemas
    {
        get => _listaTemas;
        set => SetProperty(ref _listaTemas, value);
    }

    // =========================
    // SORTEO ACTUAL (CREAR / EDITAR)
    // =========================
    private Sorteo _nuevoSorteo;
    public Sorteo NuevoSorteo
    {
        get => _nuevoSorteo;
        set => SetProperty(ref _nuevoSorteo, value);
    }

    // =========================
    // COMMANDS
    // =========================
    public ICommand GuardarCommand { get; }
    public ICommand EliminarCommand { get; }
    public ICommand EditarCommand { get; }
    public ICommand AbrirModalCommand { get; }
    public ICommand VerBoletasCommand { get; }

    // =========================
    // CONSTRUCTOR
    // =========================
    public SorteosViewModel()
    {
        _sorteoRepository = new SorteoRepository();
        _temaRepository = new TemaRepository();
        _boletaRepository = new BoletaRepository();
        _premioRepository = new PremioRepository();
        _temaService = new TemaService(_temaRepository);

        _configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        ListaSorteos = new ObservableCollection<Sorteo>();
        ListaTemas = new ObservableCollection<Tema>();

        NuevoSorteo = new Sorteo { FechaEvento = DateTime.Now };

        GuardarCommand = new RelayCommand(async () => await GuardarSorteo());
        EliminarCommand = new RelayCommand(async p => await EliminarSorteo(p));
        EditarCommand = new RelayCommand(async p => await EditarSorteo(p));
        AbrirModalCommand = new RelayCommand(async () => await AbrirModal());
        VerBoletasCommand = new RelayCommand(AbrirBoletas);

        _ = CargarDatosAsync();
    }

    // =========================
    // CARGAR DATOS
    // =========================
    public async Task CargarDatosAsync()
    {
        try
        {
            var sorteos = (await _sorteoRepository.GetActivosAsync()).ToList();
            var temas = (await _temaRepository.GetActivosAsync()).ToList();
            var temasDict = temas.ToDictionary(t => t._Id);

            foreach (var s in sorteos)
            {
                s.TemaNombre = (s.TemaId != ObjectId.Empty &&
                                temasDict.TryGetValue(s.TemaId, out var tema))
                    ? tema.Nombre
                    : "Sin tema";
            }

            ListaSorteos.Clear();
            foreach (var s in sorteos)
                ListaSorteos.Add(s);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error cargando sorteos",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    // =========================
    // ABRIR MODAL (CREAR)
    // =========================
    private async Task AbrirModal()
    {
        _esEdicion = false;
        await CargarTemasAsync();

        NuevoSorteo = new Sorteo
        {
            _Id = ObjectId.GenerateNewId(),
            FechaEvento = DateTime.Now,
            TemaId = ObjectId.Empty
        };

        AbrirVentanaModal();
    }

    // =========================
    // EDITAR
    // =========================
    private async Task EditarSorteo(object parametro)
    {
        if (parametro is not Sorteo sorteoSeleccionado) return;

        _esEdicion = true;
        await CargarTemasAsync();

        NuevoSorteo = new Sorteo
        {
            _Id = sorteoSeleccionado._Id,
            Nombre = sorteoSeleccionado.Nombre,
            FechaEvento = sorteoSeleccionado.FechaEvento,
            Valor = sorteoSeleccionado.Valor,
            OportunidadesPorBoleta = sorteoSeleccionado.OportunidadesPorBoleta,
            CantidadCifras = sorteoSeleccionado.CantidadCifras,
            TemaId = sorteoSeleccionado.TemaId
        };

        AbrirVentanaModal();
    }

    // =========================
    // CARGAR TEMAS
    // =========================
    private async Task CargarTemasAsync()
    {
        try
        {
            var temas = (await _temaRepository.GetActivosAsync()).ToList();

            ListaTemas.Clear();
            ListaTemas.Add(new Tema { _Id = ObjectId.Empty, Nombre = "Seleccione..." });

            foreach (var tema in temas)
                ListaTemas.Add(tema);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error cargando temas",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    // =========================
    // GUARDAR (CREATE / UPDATE)
    // =========================
    private async Task GuardarSorteo()
    {
        if (string.IsNullOrWhiteSpace(NuevoSorteo.Nombre))
        { MessageBox.Show("El nombre es obligatorio"); return; }

        if (NuevoSorteo.Valor <= 0)
        { MessageBox.Show("El valor debe ser mayor a 0."); return; }

        if (NuevoSorteo.OportunidadesPorBoleta <= 0)
        { MessageBox.Show("Debe seleccionar una cantidad de oportunidades por boleta"); return; }

        if (NuevoSorteo.CantidadCifras <= 0)
        { MessageBox.Show("Debe seleccionar una cantidad de cifras"); return; }

        if (NuevoSorteo.FechaEvento == DateTime.MinValue)
        { MessageBox.Show("Debe seleccionar fecha del sorteo"); return; }

        if (NuevoSorteo.TemaId == ObjectId.Empty)
        { MessageBox.Show("Debe seleccionar un tema"); return; }

        string mensaje = _esEdicion
            ? $"¿Deseas editar el sorteo \"{NuevoSorteo.Nombre}\"?"
            : $"¿Deseas guardar el sorteo \"{NuevoSorteo.Nombre}\"?";

        var resultado = MessageBox.Show(mensaje, "Confirmación",
            MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (resultado != MessageBoxResult.Yes) return;

        if (_esEdicion)
        {
            await _sorteoRepository.UpdateAsync(NuevoSorteo);

            var original = ListaSorteos.FirstOrDefault(s => s._Id == NuevoSorteo._Id);
            if (original != null)
            {
                original.Nombre = NuevoSorteo.Nombre;
                original.FechaEvento = NuevoSorteo.FechaEvento;
                original.Valor = NuevoSorteo.Valor;
                original.OportunidadesPorBoleta = NuevoSorteo.OportunidadesPorBoleta;
                original.CantidadCifras = NuevoSorteo.CantidadCifras;
                original.TemaId = NuevoSorteo.TemaId;
            }
        }
        else
        {
            await _sorteoRepository.CreateAsync(NuevoSorteo);
            ListaSorteos.Add(NuevoSorteo);
        }

        _esEdicion = false;
        CerrarVentana();
    }

    // =========================
    // ELIMINAR
    // =========================
    private async Task EliminarSorteo(object parametro)
    {
        if (parametro is not Sorteo sorteo) return;

        var confirm = MessageBox.Show(
            $"¿Eliminar el sorteo '{sorteo.Nombre}'?",
            "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Warning);

        if (confirm != MessageBoxResult.Yes) return;

        await _sorteoRepository.DeleteAsync(sorteo._Id);
        ListaSorteos.Remove(sorteo);
    }

    // =========================
    // ABRIR BOLETAS
    // =========================
    private void AbrirBoletas(object parametro)
    {
        try
        {
            if (parametro is not Sorteo sorteoSeleccionado)
            {
                MessageBox.Show("El parámetro recibido no es un Sorteo válido.");
                return;
            }

            IBoleteriaService boletaService = new BoleteriaService(_boletaRepository);
            IPdfService pdfService = new PdfService(_temaService, _configuration);
            IPremioService premioService = new PremioService(_premioRepository);

            var boletasVM = new BoleteriaViewModel(
                sorteoSeleccionado, boletaService, pdfService, premioService);

            var boletasPage = new Boleteria.Presentation.Views.Boleto.BoletaPage(boletasVM);

            var window = Application.Current.Windows
                .OfType<MainWindow>()
                .FirstOrDefault();

            if (window == null)
            {
                MessageBox.Show("No se encontró una instancia activa de MainWindow.");
                return;
            }

            window.MainFrame.Navigate(boletasPage);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}");
        }
    }

    // =========================
    // MÉTODOS AUXILIARES
    // =========================
    private void AbrirVentanaModal()
    {
        var main = Application.Current.MainWindow;

        Window modal = _esEdicion
            ? new EditarSorteoWindow()
            : new RegistrarSorteoWindow();

        modal.Owner = main;
        modal.DataContext = this;
        modal.WindowStartupLocation = WindowStartupLocation.CenterOwner;
        modal.ResizeMode = ResizeMode.NoResize;
        modal.ShowInTaskbar = false;

        modal.ShowDialog();
        _ = CargarDatosAsync();
    }

    private void CerrarVentana()
    {
        Application.Current.Windows
            .OfType<Window>()
            .FirstOrDefault(w => w.DataContext == this)
            ?.Close();
    }
}