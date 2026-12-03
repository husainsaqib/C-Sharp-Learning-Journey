using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp7
{
    internal class Square
    {
        public void square()
        {
            Console.WriteLine("Enter the Number");
            int x=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(x * x);

        }
    }
}
