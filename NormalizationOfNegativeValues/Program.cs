using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NormalizationOfNegativeValues
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"Введите длину массива");
            int n = int.Parse(Console.ReadLine());

            int[] array = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"array({i})");
                array[i] = int.Parse(Console.ReadLine());
            }

            for (int i = 0; i < n; i++)
            {
                array[i] = array[i] < 0 ? 0 : array[i];
            }
            Console.WriteLine(string.Join(" ", array));
        }
    }
}
