using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.TatarinovDA.Sprint6.Task3.V30.Lib
{
    public class DataService : ISprint6Task3V30
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0); 
            int cols = matrix.GetLength(1); 
            int[,] result = (int[,])matrix.Clone();

            int lastRowIndex = 4;

            for (int j = 0; j < cols; j++)
            {
                if (result[lastRowIndex, j] % 2 == 0)
                {
                    result[lastRowIndex, j] = 0; 
                }
            }

            return result;
        }
    }
}
