using Tyuiu.PuzeyichukYA.Sprint4.Task5.V10.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint4.Task5.V10.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[5, 5] {
                { 1, -2, 3, 4, -5 },
                { 6, 7, -8, 9, 10 },
                { -1, -2, -3, -4, -5 },
                { 2, 3, 4, 5, 6 },
                { 0, -1, 1, 0, -4 }
            };

            int expected = 61;
            int actual = ds.Calculate(matrix);

            Assert.AreEqual(expected, actual);
        }
    }
}