using Boleteria.Presentation.ViewModels;
using System.Windows.Controls;

namespace Boleteria.Presentation.Views.Boleto
{
    public partial class BoletaPage : Page
    {
        public BoletaPage(BoleteriaViewModel vm)
        {
            InitializeComponent();
            DataContext = vm;
        }
    }
}