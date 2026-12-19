using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Date
    {
        int month;
        int year;
        int day;
        public Date(int month, int year, int day)
        {
            this.month = month;
            this.year = year;
            this.day = day;
        }
        public void getMonth()
        {
            Console.WriteLine("Enter Month");
            this.month=Convert.ToInt32(Console.ReadLine());
        }
        public void getYear()
        {
            Console.WriteLine("Enter Year");
            this.year = Convert.ToInt32(Console.ReadLine());
        }
        public void getDay()
        {
            Console.WriteLine("Enter Day");
            this.day= Convert.ToInt32(Console.ReadLine());
        }
        public int setMonth()
        {
            return this.month;
        }
        public int setYear()
        {
            return this.year;
        }
        public int setDay()
        {
            return this.day;
        }
    }
}
