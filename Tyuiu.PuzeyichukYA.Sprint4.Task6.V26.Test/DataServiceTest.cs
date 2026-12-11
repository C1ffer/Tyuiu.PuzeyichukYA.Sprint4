using Tyuiu.PuzeyichukYA.Sprint4.Task6.V26.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint4.Task6.V26.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            string[] array = { "Тюмень", "Тамбов", "Томск", "Омск", "Орёл" };

            string[] expected = { "Тюмень", "Тамбов" };

            string[] actual = ds.Calculate(array);

            CollectionAssert.AreEqual(expected, actual);
        }
    }
}