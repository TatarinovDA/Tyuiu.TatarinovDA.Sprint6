using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.TatarinovDA.Sprint6.Task2.V3.Lib;
namespace Tyuiu.TatarinovDA.Sprint6.Task2.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();

            double[] res = ds.GetMassFunction(-5, 5);
            Assert.AreEqual(11, res.Length);
            Assert.AreEqual(-2, res[5]);
        }
    }
}
