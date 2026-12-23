using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Tyuiu.TsafakA.Sprint0.Task3.V26.Lib;

namespace Tyuiu.TsafakA.Sprint0.Task3.V26.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckValid()
        {
            Assert.AreEqual(10, DataService.Sum(5, 5));
        }
    }
}
