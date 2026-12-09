using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.TatarinovDA.Sprint6.Task7.V27.Lib;

namespace Tyuiu.TatarinovDA.Sprint6.Task7.V27.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            string tempFilePath = "TestMatrix.csv";

            string[] testLines = {
                "1;2;3;4;5",
                "6;7;8;9;10",
                "11;12;13;14;15",
                "16;17;18;19;20",
                "-5;-2;3;-4;5" 
            };
            File.WriteAllLines(tempFilePath, testLines);

            DataService ds = new DataService();
            int[,] result = ds.GetMatrix(tempFilePath);

            Assert.AreEqual(5, result.GetLength(0));
            Assert.AreEqual(5, result.GetLength(1));

            Assert.AreEqual(-1, result[4, 0]); 
            Assert.AreEqual(-1, result[4, 1]); 
            Assert.AreEqual(3, result[4, 2]);  
            Assert.AreEqual(-1, result[4, 3]); 
            Assert.AreEqual(5, result[4, 4]);  

            Assert.AreEqual(1, result[0, 0]);

            if (File.Exists(tempFilePath)) File.Delete(tempFilePath);
        }
    }
}
