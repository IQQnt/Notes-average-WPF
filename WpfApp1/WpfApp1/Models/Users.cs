using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.ViewModels;

namespace WpfApp1.Models
{
    public class Users : ViewModelBase
    {
        public string Name { get; set; }
        public int Id { get; set; }
    }
}
