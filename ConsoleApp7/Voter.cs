using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp7
{
    internal class Voter
    {
        public bool isEligible()
        {
            Console.WriteLine("Enter age");
            int age=Convert.ToInt32(Console.ReadLine());
            if(age>=18)
                return true;
            else
                return false;
        }
    }
}
