using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Calculator_DLL_Project;

namespace CalculatorTests
{
    public class UnitTests
    {
        [Test,Order(1)]
        [TestCase(15,35,50)]
        [TestCase(10,45,55)]
        [TestCase(20,50,60)]

        public void AddMethodTest(int num1, int num2 , int expected)
        {
            Calculator obj = new Calculator();
            int result = obj.Add(num1, num2);
            Assert.AreEqual(expected,result);
        }

    }
}