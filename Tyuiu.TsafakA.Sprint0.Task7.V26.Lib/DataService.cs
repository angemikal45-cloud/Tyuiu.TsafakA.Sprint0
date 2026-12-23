using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tyuiu.TsafakA.Sprint0.Task7.V26.Lib
{
    public class DataService
    {
        public static int[] AdditionArrays(int[] numsOne, int[] numsTwo)
        {
            int[] resultnums = new int[5];
            for (var i = 0; i < resultnums.Length; i++)
            {
                resultnums[i] = numsOne[i] + numsTwo[i];
            }
            return resultnums;
        }
    }
}
