using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp7
{
    public class Rectangle
    {
        public void area()
        {
            Console.WriteLine("Enter length and breadth");
            int x = Convert.ToInt32(Console.ReadLine());
            int y = Convert.ToInt32(Console.ReadLine());

            int area = x * y;
            Console.WriteLine("Area of Rectangle:{0}", area);

        }
    }
}
