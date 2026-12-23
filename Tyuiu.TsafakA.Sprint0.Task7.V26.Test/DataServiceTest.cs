using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Tyuiu.TsafakA.Sprint0.Task7.V26.Lib;

namespace Tyuiu.TsafakA.Sprint0.Task7.V26.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckAdditionArraysValid()
        {
            var nums1 = new int[] { 1, 1, 1, 1, 1,};
            var nums2 = new int[] { 2, 2, 2, 2, 2, };
            var nums3 = new int[] { 3, 3, 3, 3, 3 };

            int[] res = DataService.AdditionArrays(nums1, nums2);

            CollectionAssert.AreEqual(nums3, res);

        }
    }
}
