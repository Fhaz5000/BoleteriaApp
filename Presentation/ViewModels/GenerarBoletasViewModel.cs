//using Boleteria.Application.Interfaces.Services;
//using Boleteria.Core.Models;
//using Boleteria.Presentation.Commands;
//using System.Collections.ObjectModel;
//using System.Threading.Tasks;
//using System.Windows;
//using System.Windows.Input;

//namespace Boleteria.Presentation.ViewModels
//{
//    public class GenerarBoletasViewModel : BaseViewModel
//    {
//        private readonly IBoleteriaService _boleteriaService;

//        public string SorteoId { get; set; }
//        public int Cantidad { get; set; }
//        public int Oportunidades { get; set; }
//        public decimal Precio { get; set; }

//        public ObservableCollection<Boleta> BoletasGeneradas { get; set; }
//            = new ObservableCollection<Boleta>();

//        public ICommand GenerarCommand { get; }

//        //public GenerarBoletasViewModel(IBoleteriaService boleteriaService)
//        //{
//        //    _boleteriaService = boleteriaService;
//        //    GenerarCommand = new RelayCommand(async () => await GenerarBoletas());

//        //}

//        //private async Task GenerarBoletas()
//        //{
//        //    if (string.IsNullOrEmpty(SorteoId))
//        //    {
//        //        MessageBox.Show("Debe seleccionar un sorteo");
//        //        return;
//        //    }

//        //    var resultado = await _boleteriaService.GenerarBoletasAsync(SorteoId,Cantidad);

//        //    BoletasGeneradas.Clear();

//        //    foreach (var b in resultado)
//        //        BoletasGeneradas.Add(b);

//        //    MessageBox.Show("Boletas generadas correctamente");
//        //}
//    }
//}
