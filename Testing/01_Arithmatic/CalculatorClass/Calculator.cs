using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Calculator_DLL_Project
{
    public class Calculator
    {
        public int Add(int x, int y)
        {
            return x + y;
        }

        public int Sub(int a, int b)
        {
            if (a < b)
            {
                throw new ArgumentException($"{a} is less than {b}");
            }
            return a - b;
        }
        public int Multiple(int a , int b)
        {
            return a * b;
        }

        public int Divide(int a, int b)
        {
            if(b==0)
                throw new DivideByZeroException("Not possible to divide by zero");
            return a / b;
        }
    }
}