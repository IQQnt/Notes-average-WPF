using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.Models
{
    public class Statistics : Users
    {
        public double grade1 { get; set; }
        public double grade2 { get; set; }
        public double grade3 { get; set; }
        public double Average { get; set; }
        public string Status { get; set; }
        public double Lowest {  get; set; }


    }
}
