using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.Models;

namespace WpfApp1.Services
{
    public class SharedService
    {
        public ObservableCollection<Statistics> Users { get; } = new ObservableCollection<Statistics>();

        public void AddUser(Statistics user)
        {
            Users.Add(user);
        }

    }
}
