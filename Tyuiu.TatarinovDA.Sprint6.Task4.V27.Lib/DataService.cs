using System; // Обязательно для Math
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.TatarinovDA.Sprint6.Task4.V27.Lib
{
    public class DataService : ISprint6Task4V27
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] resultArray = new double[count];
            int index = 0;

            for (double x = startValue; x <= stopValue; x += 1.0)
            {
                double result;

                if (x + 1 == 0)
                {
                    result = 0;
                }
                else
                {
                    double part1 = Math.Cos(x) / (x + 1);
                    double part2 = Math.Cos(x) * 1.3;
                    double part3 = 3 * x;

                    result = part1 - part2 + part3;
                }

                resultArray[index] = Math.Round(result, 2);
                index++;
            }

            return resultArray;
        }
    }
}
