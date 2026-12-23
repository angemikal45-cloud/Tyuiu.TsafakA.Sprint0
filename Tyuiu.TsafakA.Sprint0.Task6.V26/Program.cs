using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tyuiu.TsafakA.Sprint0.Task6.V26.Lib;

namespace Tyuiu.TsafakA.Sprint0.Task6.V26
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[] { 1, 2, 3, 4, 5 };

            Console.WriteLine("Sum numbers { 1, 2, 3, 4, 5 } = " + DataService.AdditionArray(numbers));
            Console.WriteLine("Substraction numbers { 1, 2, 3, 4, 5 } = " + DataService.SubstractionArray(numbers));
            Console.WriteLine("Multiplication numbers { 1, 2, 3, 4, 5 } = " + DataService.MultiplicationArray(numbers));

            Console.ReadKey();
        }
    }
}
