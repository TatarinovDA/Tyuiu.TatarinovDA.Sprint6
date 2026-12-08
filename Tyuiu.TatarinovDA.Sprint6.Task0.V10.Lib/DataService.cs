using System;
namespace Tyuiu.TatarinovDA.Sprint6.Task0.V10.Lib
{
    public class DataService
    {
        public double Calculate(double x)
        {
            double result = 2.12 * Math.Pow(x, 3) + 1.05 * Math.Pow(x, 2) + 4.1 * x * 2;
            return Math.Round(result, 3);
        }
    }
}
