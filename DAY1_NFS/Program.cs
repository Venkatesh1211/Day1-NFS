using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAY1_NFS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Hello World
            Console.WriteLine("Hello, World!");

            // Sum of two numbers (fixed values)
            int a = 10;
            int b = 20;
            int sum = a + b;
            Console.WriteLine("Sum of 10 and 20 is: " + sum);

            // Sum using user input
            Console.WriteLine("Enter first number:");
            int num1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter second number:");
            int num2 = Convert.ToInt32(Console.ReadLine());

            int result = num1 + num2;
            Console.WriteLine("Sum is: " + result);

            // Keep console open
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}