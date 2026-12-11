using Tyuiu.PuzeyichukYA.Sprint4.Task6.V26.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint4.Task6.V26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #4 | Выполнил: Пузейчук Я. А. | ПИНб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4                                                               *");
            Console.WriteLine("* Тема: Класс Array                                                       *");
            Console.WriteLine("* Задание #6                                                              *");
            Console.WriteLine("* Вариант #26                                                             *");
            Console.WriteLine("* Выполнил: Пузейчук Я. А. | ПИНб-26-1                                    *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан строковый массив данных [\"Тюмень\", \"Тамбов\", \"Томск\", \"Омск\",   *");
            Console.WriteLine("* \"Орёл\"], используя класс Array, выведите элементы массива,              *");
            Console.WriteLine("* длина которых больше 5 символов.                                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string[] array = { "Тюмень", "Тамбов", "Томск", "Омск", "Орёл" };

            Console.WriteLine("Исходный массив:");
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write(array[i] + "\t");
            }
            Console.WriteLine();

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            string[] result = ds.Calculate(array);

            Console.WriteLine("Элементы, длина которых больше 5 символов:");
            for (int i = 0; i < result.Length; i++)
            {
                Console.Write(result[i] + "\t");
            }
            Console.WriteLine();

            Console.ReadKey();
        }
    }
}