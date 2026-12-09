using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization; 
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.TatarinovDA.Sprint6.Task5.V8.Lib
{
    public class DataService : ISprint6Task5V8
    {
        public double[] LoadFromDataFile(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"Файл по пути {path} не найден.");
            }

            string[] lines = File.ReadAllLines(path);
            List<double> resultList = new List<double>();

            foreach (string line in lines)
            {
                string[] parts = line.Split(new char[] { ' ', '\t', ';' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string part in parts)
                {
                    string cleanPart = part.Replace(',', '.');

                    if (double.TryParse(cleanPart, NumberStyles.Any, CultureInfo.InvariantCulture, out double number))
                    {
                        if (number < 0)
                        {
                            resultList.Add(Math.Round(number, 3));
                        }
                    }
                }
            }

            return resultList.ToArray();
        }
    }
}
