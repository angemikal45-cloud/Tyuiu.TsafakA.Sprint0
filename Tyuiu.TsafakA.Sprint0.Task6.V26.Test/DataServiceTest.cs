using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Tyuiu.TsafakA.Sprint0.Task6.V26.Lib;

namespace Tyuiu.TsafakA.Sprint0.Task6.V26.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckAdditionArrayValid()
        {
            var numbers = new int[] { 1, 2, 3, 4, 5 };
            var res = DataService.AdditionArray(numbers);

            Assert.AreEqual(15, res) ;
        }

        [TestMethod]
        public void CheckSubstractionArrayValid()
        {
            var numbers = new int[] { 1, 2, 3, 4, 5 };
            var res = DataService.SubstractionArray(numbers);

            Assert.AreEqual(-15, res);
        }

        [TestMethod]
        public void CheckMultiplicationArrayValid()
        {
            var numbers = new int[] { 1, 2, 3, 4, 5 };
            var res = DataService.MultiplicationArray(numbers);

            Assert.AreEqual(120, res);
        }
    }
}
