using Microsoft.Extensions.DependencyInjection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp1.Models;
using WpfApp1.View;
using WpfApp1.ViewModels;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {


        public MainWindow()
        {
            InitializeComponent();
            DataContext = App.ServiceProvider.GetService<MainWindowViewModel>();
        }
        

        private void btnListUsers_Click(object sender, RoutedEventArgs e)
        {
            // Ocultar contenido principal y mostrar el Frame
            //MainContent.Visibility = Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Visible;

            // Navegar a la Pagina
            MainFrame.NavigationService.Navigate(new ViewRegistered());
            //MainFrame.Navigate(new ViewRegistered());
        }

        // Método público para regresar (lo llamarás desde ViewRegistered)
        public void ReturnToMainView()
        {
            MainFrame.Visibility = Visibility.Collapsed;
            MainContent.Visibility = Visibility.Visible;

            // Limpiar navegación si es necesario
            //MainFrame.Content = null;
        }

    }
}