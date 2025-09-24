using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Core.Feature;

namespace UnitTest
{
    [TestClass]
  public class CalculatorTest
    {
        [TestMethod]
        public void Add_Twomembers_Return()
        {
            
            //Arange
            var Calculator = new Calculator();

            //Act into value
            int result = Calculator.Add(55, 5);

            //AssertAreEqual
            Assert.AreEqual(60, result);
        }
    }
}
