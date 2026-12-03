using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp7
{
    public class Swap
    {
        public void swap()
        {
            Console.WriteLine("Enter two numbers");
            int x = Convert.ToInt32(Console.ReadLine());
            int y = Convert.ToInt32(Console.ReadLine());
            int temp;
            temp = x;
            x = y;
            y = temp;
            Console.WriteLine("after swapping first number:{0}\nSecond Number:{1}", x, y);

        }
    }
}
