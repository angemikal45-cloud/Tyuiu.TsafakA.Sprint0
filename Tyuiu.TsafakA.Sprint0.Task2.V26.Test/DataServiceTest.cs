using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Tyuiu.TsafakA.Sprint0.Task2.V26.Lib;

namespace Tyuiu.TsafakA.Sprint0.Task2.V26.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckGetMessageValid()
        {

            var name = "Ange";
            var res = DataService.GetMessage(name);

            Assert.AreEqual("Hello I'm Ange", res);
        }
    }
}
