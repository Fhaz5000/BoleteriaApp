using System;
using System.Windows;
using System.Windows.Controls;
using Boleteria.Presentation.ViewModels;
using Boleteria.Core.Models;

namespace Boleteria.Presentation.Views.Sorteos
{
    public partial class SorteosPage : Page
    {
        public SorteosViewModel ViewModel { get; set; }

        public SorteosPage()
        {
            InitializeComponent();

            // Se instancia el ViewModel y se asigna al DataContext
            ViewModel = new SorteosViewModel();
            this.DataContext = ViewModel;
        }

        // Manejador para el botón Eliminar dentro del DataGrid
        //private async void BtnEliminar_Click(object sender, RoutedEventArgs e)
        //{
        //    // 1. Obtener el objeto Sorteo de la fila seleccionada
        //    var boton = sender as Button;
        //    var sorteo = boton?.DataContext as Sorteo;

        //    if (sorteo != null)
        //    {
        //        // 2. Confirmación antes de eliminar (Buena práctica de UX)
        //        var resultado = MessageBox.Show(
        //            $"¿Está seguro de eliminar el sorteo '{sorteo.Nombre}'? Esta acción no se puede deshacer.",
        //            "Confirmar Eliminación",
        //            MessageBoxButton.YesNo,
        //            MessageBoxImage.Warning);

        //        if (resultado == MessageBoxResult.Yes)
        //        {
        //            try
        //            {
        //                // 3. Ejecutar el comando de eliminación pasando el ID
        //                // Esto eliminará el documento en MongoDB y actualizará la lista en tiempo real
        //                await ViewModel.EliminarSorteo(sorteo.Id);

        //                MessageBox.Show("Sorteo eliminado exitosamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
        //            }
        //            catch (Exception ex)
        //            {
        //                MessageBox.Show($"Error al eliminar de la base de datos: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        //            }
        //        }
        //    }
        //}

        // Manejador para el botón Editar (opcional para cargar en el formulario)
        private void BtnEditar_Click(object sender, RoutedEventArgs e)
        {
            var boton = sender as Button;
            var sorteo = boton?.DataContext as Sorteo;

            if (sorteo != null)
            {
                // Carga el sorteo seleccionado en la propiedad NuevoSorteo del ViewModel
                // para que aparezca en el formulario lateral
                ViewModel.NuevoSorteo = sorteo;
            }
        }
    }
}