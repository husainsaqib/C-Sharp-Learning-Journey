
using System;
interface Shape
{
    double area();

    double volume();
}

class Cube : Shape
{
    int x = 10;

    public double area()
    {
        return 6 * x * x;
    }

    public double volume()
    {
        return x * x * x;
    }
}

class Circle : Shape
{
    int radius = 10;

    public double area()
    {
        return Math.PI * radius * radius;
    }

    public double volume()
    {
        return 0;
    }
}
class PolymorphismTest
{
    static void Main()
    {
        Shape[] shapes =
        {
            new Cube(),
            new Circle()
        };

        foreach (Shape s in shapes)
        {
            Console.WriteLine("Area: " + s.area());
            Console.WriteLine("Volume: " + s.volume());

            Console.WriteLine("----------------");
        }
    }
}
