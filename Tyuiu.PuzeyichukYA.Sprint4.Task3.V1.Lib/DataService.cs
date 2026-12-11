using tyuiu.cources.programming.interfaces.Sprint4;
namespace Tyuiu.PuzeyichukYA.Sprint4.Task3.V1.Lib
{
    public class DataService : ISprint4Task3V1
    {
        public int Calculate(int[,] array)
        {
            int sum = 0;
            int rows = array.GetLength(0);
            int cols = array.GetLength(1);
            for (int i = 0; i < rows; i++)
            {
                sum += array[i, cols - 1];
            }
            return sum;
        }
    }
}