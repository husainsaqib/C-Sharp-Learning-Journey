using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp7
{
    public class Average
    {
        public void average()
        {
            Console.WriteLine("Enter three numbers");
            int x = Convert.ToInt32(Console.ReadLine());
            int y = Convert.ToInt32(Console.ReadLine());
            int z = Convert.ToInt32(Console.ReadLine());
            int avg = (x + y + z) / 3;
            Console.WriteLine(avg);
        }

    }
}
