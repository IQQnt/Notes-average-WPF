using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.ViewModels
{
    public class ViewRegisteredViewModel : ViewModelBase
    {
        private readonly SharedService _sharedService;
        public ObservableCollection<Statistics> Users => _sharedService.Users;

        public int UserCount => Users.Count;

        // El contenedor DI automáticamente pasa la MISMA instancia de SharedService
        public ViewRegisteredViewModel(SharedService sharedService)
        {
            _sharedService = sharedService;
            //AddSpecialItem();
        }

        public void AddSpecialItem()
        {
            _sharedService.AddUser(new Statistics
            {
                Name = "Desde SecondViewModel",
                Id = 21
            });
        }


    }
}
