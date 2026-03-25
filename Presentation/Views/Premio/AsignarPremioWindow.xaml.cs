using Boleteria.Presentation.ViewModels;
using System.Windows;

namespace Boleteria.Presentation.Views.Premios
{
    public partial class AsignarPremioWindow : Window
    {
        public AsignarPremioWindow(AsignarPremioViewModel vm)
        {
            InitializeComponent();
            DataContext = vm;
            vm.Cerrar += () => Dispatcher.Invoke(Close);
        }
    }
}