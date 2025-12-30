using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.ViewModels
{
    public class Average : Users
    {
        public float grade1 { get; set; }
        public float grade2 { get; set; }
        public float grade3 { get; set; }
        public float CltedAverage { get; private set; }

        public float CalculateAverage()
        {
            return CltedAverage = (grade1 + grade2 + grade3) / 3;

        }

    }
}
