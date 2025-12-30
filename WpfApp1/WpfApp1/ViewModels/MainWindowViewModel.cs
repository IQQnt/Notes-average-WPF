using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly SharedService _sharedService;
        public ObservableCollection<Statistics> Users => _sharedService.Users;


        private string _name;
        public string? Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                    ((RelayCommand)CalculateCommand).NotifyCanExecuteChanged();
                    ((RelayCommand)CleanCommand).NotifyCanExecuteChanged();
                }
            }
        }

        private int? _id;
        public int? Id
        {
            get => _id;
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged();
                    ((RelayCommand)CalculateCommand).NotifyCanExecuteChanged();
                    ((RelayCommand)CleanCommand).NotifyCanExecuteChanged();
                }
            }
        }

        private double? _grade1;
        public double? Grade1
        {
            get => _grade1;
            set
            {
                if (_grade1 != value)
                {
                    _grade1 = value;
                    OnPropertyChanged();
                    ((RelayCommand)CalculateCommand).NotifyCanExecuteChanged();
                    ((RelayCommand)CleanCommand).NotifyCanExecuteChanged();
                }
            }
        }

        private double? _grade2;
        public double? Grade2
        {
            get => _grade2;
            set
            {
                if (_grade2 != value)
                {
                    _grade2 = value;
                    OnPropertyChanged();
                    ((RelayCommand)CalculateCommand).NotifyCanExecuteChanged();
                    ((RelayCommand)CleanCommand).NotifyCanExecuteChanged();
                }
            }
        }

        private double? _grade3;
        public double? Grade3
        {
            get => _grade3;
            set
            {
                if (_grade3 != value)
                {
                    _grade3 = value;
                    OnPropertyChanged();
                    ((RelayCommand)CalculateCommand).NotifyCanExecuteChanged();
                    ((RelayCommand)CleanCommand).NotifyCanExecuteChanged();
                }
            }
        }

        private double? _average;
        public double? Average
        {
            get => _average;
            set
            {
                if (_average != value)
                {
                    _average = value;
                    OnPropertyChanged();
                    ((RelayCommand)CalculateCommand).NotifyCanExecuteChanged();
                    ((RelayCommand)CleanCommand).NotifyCanExecuteChanged();
                }
            }
        }

        private double? _lowest;
        public double? Lowest
        {
            get => _lowest;
            set
            {
                if (_lowest != value)
                {
                    _lowest = value;
                    OnPropertyChanged();
                    ((RelayCommand)CalculateCommand).NotifyCanExecuteChanged();
                    ((RelayCommand)CleanCommand).NotifyCanExecuteChanged();
                }
            }
        }


        private string? _status;
        public string? Status
        {
            get => _status;
            set
            {
                if (_status != value)
                {
                    _status = value;
                    OnPropertyChanged();
                    ((RelayCommand)CalculateCommand).NotifyCanExecuteChanged();
                    ((RelayCommand)CleanCommand).NotifyCanExecuteChanged();
                }
            }
        }


        public ICommand CalculateCommand { get; }
        public ICommand CleanCommand { get; }

        public MainWindowViewModel(SharedService sharedService)
        {
            _sharedService = sharedService;

            CalculateCommand = new RelayCommand(CalculateAction, CanCalculate);
            CleanCommand = new RelayCommand(CleanAction, CanClean);
        }

        private void CalculateAction()
        {
            // Implement the logic to calculate average, lowest grade, etc.
            // *AVERAGE, LOWEST, STATUS
            Average = (Grade1 + Grade2 + Grade3) / 3.0;

            // AVERAGE, *LOWEST, STATUS
            if (Grade1 <= Grade2 && Grade1 < Grade3)
            {
                Lowest = Grade1;
            }
            else if (Grade2 < Grade1 && Grade2 <= Grade3)
            {
                Lowest = Grade2;
            }
            else if (Grade3 <= Grade1 && Grade3 < Grade2)
            {
                Lowest = Grade3;
            }
            else { Lowest = Grade1; }

            // AVERAGE, LOWEST, *STATUS
            if (Average >= 10)
            {
                Status = "aprobó";
            }
            else
            {
                Status = "réprobo";
            }

            _sharedService.AddUser(new Statistics
            {
                Name = this.Name,
                Id = this.Id.Value,
                grade1 = this.Grade1.Value,
                grade2 = this.Grade2.Value,
                grade3 = this.Grade3.Value,
                Average = this.Average.Value,
                Lowest = this.Lowest.Value,
                Status = this.Status
            });


            // Agregar el usuario a la lista compartida
            //var user = new Statistics
            //{
            //    Name = this.Name,
            //    Id = this.Id.Value,
            //    grade1 = this.Grade1.Value,
            //    grade2 = this.Grade2.Value,
            //    grade3 = this.Grade3.Value,
            //    Average = this.Average.Value,
            //    Lowest = this.Lowest.Value,
            //    Status = this.Status
            //};



        }

        private bool CanCalculate()
        {
            //return true;
            return !string.IsNullOrEmpty(Name) &&
                   Id > 0 &&
                   Grade1 >= 0 &&
                   Grade2 >= 0 &&
                   Grade3 >= 0;
        }

        private void CleanAction()
        {
            Name = null;
            Id = null;
            Grade1 = null;
            Grade2 = null;
            Grade3 = null;
            Average = null;
            Lowest = null;
            Status = null;
        }

        private bool CanClean()
        {
            //limpiear unicamente si hay datos para limpiar
            return Name != null ||
                   Id != null ||
                   Grade1 != null ||
                   Grade2 != null ||
                   Grade3 != null;
        }






    }
}
