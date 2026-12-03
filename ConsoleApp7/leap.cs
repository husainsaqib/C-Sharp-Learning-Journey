using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp7
{
    public class leap
    {
        public void leapyear(int year)
        {
            if (year % 4 == 0)
            {
                Console.WriteLine("Leap Year");
            }
            else
            {
                Console.WriteLine("Not leap year");
            }
        }
    }
}
