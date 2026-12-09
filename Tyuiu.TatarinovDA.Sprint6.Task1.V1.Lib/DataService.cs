using System;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.TatarinovDA.Sprint6.Task1.V1.Lib
{
    public class DataService : ISprint6Task1V1
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] resultArray = new double[count];
            int index = 0;

            for (double x = startValue; x <= stopValue; x += 1.0)
            {
                double result;
                if (x == -2.5)
                {
                    result = 0;
                }
                else
                {
                    double part1 = Math.Cos(2 * x);
                    double part2 = Math.Sin(x) / (x + 2.5);
                    double part3 = 2 * x;

                    result = part1 + part2 + part3;
                }
                resultArray[index] = Math.Round(result, 2);
                index++;
            }
            return resultArray;
        }
    }
}
