using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp1.Services;
using WpfApp1.ViewModels;

namespace WpfApp1.View
{
    /// <summary>
    /// Lógica de interacción para ViewRegistered.xaml
    /// </summary>
    public partial class ViewRegistered : Page
    {
        public ViewRegistered()
        {
            InitializeComponent();
            DataContext = App.ServiceProvider.GetService<ViewRegisteredViewModel>();
        }

        private void GoBack_Click(object sender, RoutedEventArgs e)
        {
            if (Application.Current.MainWindow is MainWindow mainWindows)
            {
                mainWindows.ReturnToMainView();
            }
        }
    }
}
