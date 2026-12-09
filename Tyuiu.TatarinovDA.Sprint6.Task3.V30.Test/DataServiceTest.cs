using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.TatarinovDA.Sprint6.Task3.V30.Lib;

namespace Tyuiu.TatarinovDA.Sprint6.Task3.V30.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[,] matrix = {
                { -9, -4, 17, -1, -20 },
                { -19, 18, -4, 2, 14 },
                { -12, 16, -2, 7, 18 },
                { -16, 15, 4, -12, -13 },
                { -15, -4, -16, 1, -14 }
            };

            int[,] expected = {
                { -9, -4, 17, -1, -20 },
                { -19, 18, -4, 2, 14 },
                { -12, 16, -2, 7, 18 },
                { -16, 15, 4, -12, -13 },
                { -15, 0, 0, 1, 0 } 
            };

            int[,] actual = ds.Calculate(matrix);

            Assert.AreEqual(expected.GetLength(0), actual.GetLength(0));
            Assert.AreEqual(expected.GetLength(1), actual.GetLength(1));

            for (int i = 0; i < expected.GetLength(0); i++)
            {
                for (int j = 0; j < expected.GetLength(1); j++)
                {
                    Assert.AreEqual(expected[i, j], actual[i, j]);
                }
            }
        }
    }
}