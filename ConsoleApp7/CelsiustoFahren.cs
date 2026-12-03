using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace ConsoleApp7
{
    internal class CelsiustoFahren
    {
        public void CeltoFahren()
        {
            Console.WriteLine("Enter Celsius temperature");
            double c=Convert.ToDouble(Console.ReadLine());
            double f = (c * 1.8) + 32;
            Console.WriteLine("Temperature in fahrenheit:{0}", f);

        }
    }
}
