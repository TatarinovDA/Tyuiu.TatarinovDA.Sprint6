using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.TatarinovDA.Sprint6.Task6.V20.Lib;

namespace Tyuiu.TatarinovDA.Sprint6.Task6.V20.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            string tempFilePath = "TestTextFile.txt";

            string[] testLines = {
                "Привет мир",            
                "Один",                   
                "Как дела у тебя",        
                "   Пробелы   в   начале"
            };
            File.WriteAllLines(tempFilePath, testLines);

            DataService ds = new DataService();
            string result = ds.CollectTextFromFile(tempFilePath);

            string expected = "мир дела в";

            Assert.AreEqual(expected, result);

            if (File.Exists(tempFilePath)) File.Delete(tempFilePath);
        }
    }
}