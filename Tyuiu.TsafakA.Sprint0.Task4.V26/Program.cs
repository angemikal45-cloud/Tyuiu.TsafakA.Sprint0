using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tyuiu.TsafakA.Sprint0.Task4.V26.Lib;

namespace Tyuiu.TsafakA.Sprint0.Task4.V26
{
    class Program
    {
        static void Main(string[] args)
        {
            // Table operation number 5 on 5
            Console.WriteLine(DataService.Addition(5, 5) + "\n"+ 
                              DataService.Soustraction(5, 5) + "\n" + 
                              DataService.Multiplication(5, 5) + "\n" +
                              DataService.Division(5,5)
                              );
            Console.ReadKey();
        }
    }
}
