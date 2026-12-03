using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp7
{
    internal class SimpleInterest
    {
        public void sinterest()
        {
            Console.WriteLine("Enter principal Amount");
            int x=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter rate");
            int y = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter time");
            int z = Convert.ToInt32(Console.ReadLine());
            int si = (x * y * z) / 100;
            Console.WriteLine("SImple Interest is {0}", si);

        }
    }
}
