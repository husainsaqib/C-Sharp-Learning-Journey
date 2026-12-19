
using System;

class Rectangle
{
    int length;
    int width;
    public Rectangle()
    {
        length = 0;
        width = 0;
    }
    public Rectangle(int x)
    {
        length = x;
        width = x;
    }
    public Rectangle(int l, int w)
    {
        length = l;
        width = w;
    }
    public void show()
    {
        Console.WriteLine("Length = " + length);
        Console.WriteLine("Width = " + width);
        Console.WriteLine("----------------");
    }
}

class Program
{
    static void Main()
    {
        Rectangle r1 = new Rectangle();

        Rectangle r2 = new Rectangle(10);

        Rectangle r3 = new Rectangle(20, 15);

        r1.show();
        r2.show();
        r3.show();
    }
}
