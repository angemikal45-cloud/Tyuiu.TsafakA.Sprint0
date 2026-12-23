using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Tyuiu.TsafakA.Sprint0.Task5.V26.Lib;

namespace Tyuiu.TsafakA.Sprint0.Task5.V26.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
    
            public void CheckAdditionValid()
            {
                Assert.AreEqual(5, DataService.Addition(3, 2));
            }
            [TestMethod]
            public void CheckSoustractionValid()
            {
                Assert.AreEqual(5, DataService.Soustraction(10, 5));
            }

            [TestMethod]
            public void CheckMultiplicationValid()
            {
                Assert.AreEqual(25, DataService.Multiplication(5, 5));
            }

            [TestMethod]
            public void CheckDivisionValid()
            {
                Assert.AreEqual(5, DataService.Division(15, 3));
            }
        }
    }

