using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operator_overload
{
    internal class Calculator
    {
        public Calculator() { }
        public int Num1 { get; set; }
        public int Num2 { get; set; }
        // Overloading the + operator
        public static Calculator operator +(Calculator c1, Calculator c2)
        {
            Calculator result = new Calculator();
            result.Num1 = c1.Num1 + c2.Num1;
            result.Num2 = c1.Num2 + c2.Num2;
            return result;
        }
        // Overloading the - operator
        public static Calculator operator -(Calculator c1, Calculator c2)
        {
            Calculator result = new Calculator();
            result.Num1 = c1.Num1 - c2.Num1;
            result.Num2 = c1.Num2 - c2.Num2;
            return result;
        }

       public void Display()
        {
            Console.WriteLine("Num1: " + Num1);
            Console.WriteLine("Num2: " + Num2);
            Console.WriteLine("Sum: " + (Num1 + Num2));
        }
    }
}
