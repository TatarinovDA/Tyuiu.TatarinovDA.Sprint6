using System;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.TatarinovDA.Sprint6.Task2.V3.Lib
{
    public class DataService : ISprint6Task2V3
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] resultArray = new double[count];
            int index = 0;

            for (double x = startValue; x <= stopValue; x += 1.0)
            {
                double result;

                if (x + 1.2 == 0)
                {
                    result = 0;
                }
                else
                {
                    double part1 = Math.Sin(x) / (x + 1.2);
                    double part2 = Math.Cos(x) * 7 * x;

                    result = part1 + part2 - 2;
                }

                resultArray[index] = Math.Round(result, 2);
                index++;
            }

            return resultArray;
        }
    }
}
