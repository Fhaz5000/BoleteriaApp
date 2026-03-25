using Boleteria.Presentation.Views.Boleto;
using Boleteria.Presentation.Views.Sorteos;
using Boleteria.Presentation.Views.Tema;
using Boleteria.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;



namespace Boleteria.Presentation.Views.Main
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
            MainFrame.Navigate(new SorteosPage());
            // Arrancar spinner al cargar
            IniciarSpinner();
        }

        private void Dashboard_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new DashboardPage());
        }

      
        private void Sorteo_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new SorteosPage());
        }
        private void Tema_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new TemasPage());
        }
        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }
        private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Application.Current.Shutdown();
        }

        private void IniciarSpinner()
        {
            var anim = new DoubleAnimation
            {
                From = 0,
                To = 360,
                Duration = new Duration(TimeSpan.FromSeconds(0.9)),
                RepeatBehavior = RepeatBehavior.Forever
            };

            SpinTransform.BeginAnimation(RotateTransform.AngleProperty, anim);
        }

    }
}
