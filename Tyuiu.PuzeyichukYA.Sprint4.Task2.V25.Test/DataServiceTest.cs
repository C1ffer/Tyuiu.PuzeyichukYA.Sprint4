using Tyuiu.PuzeyichukYA.Sprint4.Task2.V25.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint4.Task2.V25.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            int[] array = { 3, 6, 4, 9, 5, 8, 3, 7, 9, 6, 4 };
            int res = ds.Calculate(array);
            Assert.AreEqual(4608, res);
        }
    }
}