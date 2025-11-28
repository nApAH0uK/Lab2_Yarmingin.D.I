using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_Yarmingin.D.I_.Formulas
{
    public class Formula1
    {
        public double A { get; set; }
        public double F { get; set; }

        public double Calculate()
        {
            return Math.Sin(F * A);
        }
    }
}
