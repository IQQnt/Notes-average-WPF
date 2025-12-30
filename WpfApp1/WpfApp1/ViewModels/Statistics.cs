using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.ViewModels
{
    public class Statistics : Average
    { 

        public string Status { get; private set; }
        public float Lower {  get; set; }
        
        /// <summary>

        public float Lowerr()
        {
            if (grade1 <= grade2 && grade1 < grade3)
            {
                return Lower = grade1;
            }
            else if (grade2 < grade1 && grade2 <= grade3)
            {
                return Lower = grade2;
            }
            else if (grade3 <= grade1 && grade3 < grade2)
            {
                return Lower = grade3;
            }
            else { return Lower = grade1; }
        }

        public string StatusResult()
        {
            if (CalculateAverage() < 10)
            {
                return Status = "réprobo";
            }
            else
            {
                return Status = "aprobó";
            }
        }


    }
}
