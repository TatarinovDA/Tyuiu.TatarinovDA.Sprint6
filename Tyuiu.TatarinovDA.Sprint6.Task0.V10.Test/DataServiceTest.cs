using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.TatarinovDA.Sprint6.Task0.V10.Lib;
namespace Tyuiu.TatarinovDA.Sprint6.Task0.V10.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            double x = 2;
            double expected = 37.56; // 37.560
            double actual = ds.Calculate(x);
            Assert.AreEqual(expected, actual);
        }
    }
}
