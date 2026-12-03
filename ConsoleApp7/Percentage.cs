using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp7
{
    public class Percentage
    {
        public void percentage()
        {
            Console.WriteLine("Enter the marks of 5 subjects");
            int x=Convert.ToInt32(Console.ReadLine());
            int y=Convert.ToInt32(Console.ReadLine());
            int z=Convert.ToInt32(Console.ReadLine());
            int p=Convert.ToInt32(Console.ReadLine());
            int q=Convert.ToInt32(Console.ReadLine());
            int per = (x + y + z + p + q) / 5;
            if (per >= 60)
                Console.WriteLine("First Division");
            else if (per > 50 && per <= 59)
                Console.WriteLine("Second Division");
            else if (per > 40 && per <= 49)
                Console.WriteLine("Third Division");
            else 
                Console.WriteLine("Fail");


        }

    }
}
