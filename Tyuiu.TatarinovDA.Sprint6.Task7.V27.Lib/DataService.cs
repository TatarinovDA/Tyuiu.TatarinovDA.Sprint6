using System;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.TatarinovDA.Sprint6.Task7.V27.Lib
{
    public class DataService : ISprint6Task7V27
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);
            int rows = lines.Length;

            string[] firstLine = lines[0].Split(new char[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
            int cols = firstLine.Length;

            int[,] matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                string[] parts = lines[i].Split(new char[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = Convert.ToInt32(parts[j].Trim());
                }
            }

            if (rows >= 5) 
            {
                int targetRow = 4; 
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[targetRow, j] < 0)
                    {
                        matrix[targetRow, j] = -1;
                    }
                }
            }

            return matrix;
        }
    }
}
