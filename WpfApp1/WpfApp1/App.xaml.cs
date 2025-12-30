using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;
using WpfApp1.Services;
using WpfApp1.ViewModels;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static ServiceProvider? ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // 1. Crear el contenedor de servicios
            var services = new ServiceCollection();

            // 2. Registrar el servicio como SINGLETON (una sola instancia para toda la app)
            services.AddSingleton<SharedService>();

            // 3. Registrar el ViewModel
            services.AddTransient<MainWindowViewModel>();
            services.AddTransient<ViewRegisteredViewModel>();

            // 4. Construir el proveedor
            ServiceProvider = services.BuildServiceProvider();
        }
    }

}
