using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_Yarmingin.D.I_.Formulas
{
    public class Formula2
    {
        public double A { get; set; }
        public double B { get; set; }
        public double F { get; set; }

        public double Calculate()
        {
            return Math.Cos(F * A) + Math.Sin(F * B);
        }
    }
}
