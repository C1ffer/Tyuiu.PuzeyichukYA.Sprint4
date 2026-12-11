using Tyuiu.PuzeyichukYA.Sprint4.Task7.V12.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint4.Task7.V12.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int n = 3;
            int m = 4;
            string str = "658932125478";

            int expected = 30;
            int actual = ds.Calculate(n, m, str);

            Assert.AreEqual(expected, actual);
        }
    }
}