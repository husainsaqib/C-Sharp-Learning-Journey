using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp7
{
    internal class addOdd
    {
        public void sumofsquare()
        { float sum = 1;
    
              for(float i=4;i<=25;i=i+3)
            {
                sum = sum + 1 / i;
            }
            Console.WriteLine(sum);
        }
    }
}
