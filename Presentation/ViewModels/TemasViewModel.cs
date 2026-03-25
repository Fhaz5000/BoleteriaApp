using Boleteria.Application.Interfaces.Services;
using Boleteria.Core.Models;
using Boleteria.Presentation.Commands;
using Boleteria.Presentation.ViewModels;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.IO;

public class TemasViewModel : BaseViewModel
{
    private readonly ITemaService _service;

    public ObservableCollection<Tema> ListaTemas { get; set; } = new();

    private Tema _temaActual;
    public Tema TemaActual
    {
        get => _temaActual;
        set { _temaActual = value; OnPropertyChanged(); }
    }

    // 📌 Ruta temporal (NO se guarda en BD)
    private string _rutaImagenTemporal;

    public ICommand GuardarCommand { get; }
    public ICommand EditarCommand { get; }
    public ICommand EliminarCommand { get; }
    public ICommand SeleccionarImagenCommand { get; }
    public ICommand NuevoCommand { get; }

    public TemasViewModel(ITemaService service)
    {
        _service = service;

        GuardarCommand = new RelayCommand(async _ => await Guardar());
        EditarCommand = new RelayCommand(TemaEditar);
        EliminarCommand = new RelayCommand(async x => await Eliminar(x as Tema));
        SeleccionarImagenCommand = new RelayCommand(SeleccionarImagen);
        NuevoCommand = new RelayCommand(_ => Nuevo());

        Cargar();
        Nuevo();
    }

    private async void Cargar()
    {
        var lista = await _service.GetTodosAsync();
        ListaTemas.Clear();

        foreach (var item in lista)
            ListaTemas.Add(item);
    }

    private void Nuevo()
    {
        TemaActual = new Tema();
        _rutaImagenTemporal = null;
    }

    private async Task Guardar()
    {
        try
        {
            // 📦 Si se seleccionó nueva imagen
            if (!string.IsNullOrEmpty(_rutaImagenTemporal))
            {
                string carpetaDestino = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Boleteria",
                    "ImagesTemas"
                );

                if (!Directory.Exists(carpetaDestino))
                    Directory.CreateDirectory(carpetaDestino);

                string extension = Path.GetExtension(_rutaImagenTemporal);
                string nuevoNombre = $"{Guid.NewGuid()}{extension}";
                string rutaDestino = Path.Combine(carpetaDestino, nuevoNombre);

                File.Copy(_rutaImagenTemporal, rutaDestino, true);

                // Guardar SOLO la ruta final en BD
                TemaActual.Imagen = rutaDestino;

                _rutaImagenTemporal = null;
            }

            await _service.GuardarAsync(TemaActual);

            Cargar();
            Nuevo();
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show(
                $"Error al guardar: {ex.Message}",
                "Error",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Error);
        }
    }

    private void TemaEditar(object obj)
    {
        if (obj is Tema tema)
        {
            TemaActual = tema;
            _rutaImagenTemporal = null;
        }
    }

    private async Task Eliminar(Tema tema)
    {
        if (tema == null) return;

        await _service.EliminarAsync(tema._Id);
        Cargar();
    }

    private void SeleccionarImagen()
    {
        var dialog = new OpenFileDialog();
        dialog.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.webp";

        if (dialog.ShowDialog() == true)
        {
            // Guardar temporalmente
            _rutaImagenTemporal = dialog.FileName;

            // Mostrar preview inmediata
            TemaActual.Imagen = dialog.FileName;
            OnPropertyChanged(nameof(TemaActual));
        }
    }
}