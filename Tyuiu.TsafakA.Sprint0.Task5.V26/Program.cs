using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tyuiu.TsafakA.Sprint0.Task5.V26.Lib;

namespace Tyuiu.TsafakA.Sprint0.Task5.V26
{
    class Program
    {
        static void Main(string[] args)
        {
            // Table operation number 5 on 5
            Console.WriteLine("A = 5 and B = 5");
            Console.WriteLine("A + B = " + DataService.Addition(5, 5) + "\n" +
                              "A - B = " + DataService.Soustraction(5, 5) + "\n" +
                              "A * B = " + DataService.Multiplication(5, 5) + "\n" +
                              "A / B = " + DataService.Division(5, 5)
                              );
            Console.WriteLine("for division by 0 A = 5 , B = 0");
            Console.WriteLine("A / B = " + DataService.Division(5, 0));
            Console.ReadKey();
        }
    }
}
