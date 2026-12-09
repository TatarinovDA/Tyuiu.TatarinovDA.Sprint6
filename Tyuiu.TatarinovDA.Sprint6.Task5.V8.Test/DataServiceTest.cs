using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.TatarinovDA.Sprint6.Task5.V8.Lib;

namespace Tyuiu.TatarinovDA.Sprint6.Task5.V8.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            string tempFilePath = "TestInputData.txt";
            string[] testData = {
                "-1,23456",
                "5",  
                "-3,1",    
                "0",        
                "-4,56789"  
            };
            File.WriteAllLines(tempFilePath, testData);

            DataService ds = new DataService();
            double[] result = ds.LoadFromDataFile(tempFilePath);
            double[] expected = { -1.235, -3.1, -4.568 };
            Assert.AreEqual(expected.Length, result.Length);

            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expected[i], result[i]);
            }

            if (File.Exists(tempFilePath))
            {
                File.Delete(tempFilePath);
            }
        }

        [TestMethod]
        public void FileNotFoundExceptionTest()
        {
            DataService ds = new DataService();

            Assert.ThrowsException<FileNotFoundException>(() =>
                ds.LoadFromDataFile("NonExistentFile.txt"));
        }
    }
}
