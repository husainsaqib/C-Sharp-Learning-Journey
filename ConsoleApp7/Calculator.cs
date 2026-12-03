using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp7
{
    internal class Calculator

    {
        int x;
        int y;

        public void Calc()
        {
            Console.WriteLine("Enter first Number");
            x=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Second Number");
            y=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Choice");
            Console.WriteLine("1. Addition");
            Console.WriteLine("1. Subtraction");
            Console.WriteLine("1. Multiplication");
            Console.WriteLine("1. Division");
            int c = Convert.ToInt32(Console.ReadLine());
            if (c == 1)
            {
                Console.WriteLine(x + y);
            }
            else if (c == 2)
            {
                Console.WriteLine(x - y);

            }
            else if (c == 3)
            {
                Console.WriteLine(x * y);
            }
            else if (c == 4)
            {
                Console.WriteLine(x/y);
            }
        }
    }
}
