using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_Yarmingin.D.I_.Formulas
{
    public class Formula3
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }
        public double D { get; set; }

        public double Calculate()
        {
            return C * A * A + D * B * B;
        }
    }
}
