using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_Yarmingin.D.I_.Formulas
{
    public class Formula5
    {
        public double A { get; set; }
        public double F { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public int N { get; set; }
        public int K { get; set; }

        public double Calculate()
        {
            double sum = 0;
            for (int i = 1; i <= N; i++)
            {
                for (int j = 1; j <= K; j++)
                {
                    double term1 = Math.Pow(A, i - 1) * Math.Pow(X, i);
                    double term2 = Math.Pow(F, j) * Math.Pow(Y, j);
                    double numerator = term1 + term2;
                    double denominator = (i + 1) * j;
                    sum += numerator / denominator;
                }
            }
            return sum;
        }
    }
}
