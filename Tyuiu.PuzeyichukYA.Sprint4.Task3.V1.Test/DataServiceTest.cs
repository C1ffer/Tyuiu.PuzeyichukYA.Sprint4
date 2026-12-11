using Tyuiu.PuzeyichukYA.Sprint4.Task3.V1.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint4.Task3.V1.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            int[,] array = {
                { 3, 4, 3, 4, 1 },
                { 8, 1, 6, 6, 9 },
                { 9, 8, 5, 1, 3 },
                { 1, 8, 7, 1, 2 },
                { 9, 9, 7, 5, 6 }
            };
            int res = ds.Calculate(array);
            Assert.AreEqual(21, res);
        }
    }
}