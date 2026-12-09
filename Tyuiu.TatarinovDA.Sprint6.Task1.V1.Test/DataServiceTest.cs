using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.TatarinovDA.Sprint6.Task1.V1.Lib;
namespace Tyuiu.TatarinovDA.Sprint6.Task1.V1.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int start = -5;
            int stop = 5;

            double[] res = ds.GetMassFunction(start, stop);
            Assert.AreEqual(11, res.Length);

            double expectedX0 = 1;
            Assert.AreEqual(expectedX0, res[5]);
        }
    }
}
