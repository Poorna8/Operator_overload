using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operator_overload
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Operator overloading to add two numbers");
            //step-1:create a class
            //step-2: overload the + operator
            //step-3: create an instance of the class

            // This class is currently empty and can be filled with methods for performing calculations.
            Calculator calc1 = new Calculator();
            // Setting values for the first calculator instance
            calc1.Num1 = 10;
            calc1.Num2 = 20;
            Calculator calc2 = new Calculator();
            // Setting values for the second calculator instance
            calc2.Num1 = 30;
            calc2.Num2 = 40;
            // Using the overloaded + operator to add two Calculator instances
            Calculator result = calc1 + calc2;
            // Displaying the results
            Console.WriteLine("Result of addition:");
            result.Display();
            // Using the overloaded - operator to subtract two Calculator instances
            Calculator resultSubtraction = calc1 - calc2;
            // Displaying the results of subtraction    
            Console.WriteLine("Result of subtraction:");
            resultSubtraction.Display();
        }
    }
}
