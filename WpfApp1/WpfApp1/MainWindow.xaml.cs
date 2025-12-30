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
using WpfApp1.ViewModels;
using WpfApp1.View;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static StatisticsCollection AllStatistics { get; } = new StatisticsCollection();


        public MainWindow()
        {
            InitializeComponent();
        }
        private void btnCalcule_Click(object sender, RoutedEventArgs e)
        {
            bool isValid = false;
            // Validar campos
            if (string.IsNullOrEmpty(txtNombre.Text) ||
                string.IsNullOrEmpty(txtCedula.Text) ||
                string.IsNullOrEmpty(txtNota1.Text) ||
                string.IsNullOrEmpty(txtNota2.Text) ||
                string.IsNullOrEmpty(txtNota3.Text))
            {
                MessageBox.Show("Todos los campos son requeridos", 
                                "Error", 
                                MessageBoxButton.OK, 
                                MessageBoxImage.Error);
            }
            else
            {
                isValid = true;
            }

            // Crear un objeto de Statistics y calcular los valores
            if (isValid == true)
            {
                Statistics obj = new Statistics();

                obj.Name = txtNombre.Text;
                obj.Id = int.Parse(txtCedula.Text);
                obj.grade1 = int.Parse(txtNota1.Text);
                obj.grade2 = int.Parse(txtNota2.Text);
                obj.grade3 = int.Parse(txtNota3.Text);

                txtaverage.Text = obj.CalculateAverage().ToString();
                txtlower.Text = obj.Lowerr().ToString();
                txtStatus.Text = obj.StatusResult();

                //Agregar a la coleccion
                AllStatistics.Add(obj);
            }
            

        }
        private void btnClean_Click(object sender, RoutedEventArgs e)
        {
            CleanAllBoxes();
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


        private void CleanAllBoxes()
        {
            txtNombre.Text = "";
            txtCedula.Text = "";
            txtNota1.Text = "";
            txtNota2.Text = "";
            txtNota3.Text = "";
            txtaverage.Text = "0";
            txtlower.Text = "0";
            txtStatus.Text = "null";
        }

    }
}