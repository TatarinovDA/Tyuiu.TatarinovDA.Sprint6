using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.TatarinovDA.Sprint6.Task4.V27.Lib;

namespace Tyuiu.TatarinovDA.Sprint6.Task4.V27.Test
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
            Assert.AreEqual(-0.3, res[5]);
            Assert.AreEqual(0, res[4]);
        }
    }
}
