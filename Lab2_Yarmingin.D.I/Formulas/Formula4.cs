using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_Yarmingin.D.I_.Formulas
{
    public class Formula4
    {
        public double A { get; set; }
        public double D { get; set; }
        public double C { get; set; }

        public double Calculate()
        {
            double sum = 0;
            for (int i = 0; i <= D; i++)
            {
                sum += Math.Pow(C + A, i);
            }
            return sum;
        }
    }
}
