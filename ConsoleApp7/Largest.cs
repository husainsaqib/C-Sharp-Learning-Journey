using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp7
{
    internal class Largest
    {
        public void largetofthree()
        {
            Console.WriteLine("Enter three numbers");
            int x = Convert.ToInt32(Console.ReadLine());
            int y = Convert.ToInt32(Console.ReadLine());
        
            if (x > y )
                Console.WriteLine("{0} is largest", x);
           
            else Console.WriteLine("{0} is largest", y);
           
        }
    }
}
