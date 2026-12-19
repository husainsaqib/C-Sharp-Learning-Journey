
using System;
abstract class Shape
{
    protected string color;

    public void setColor(string color)
    {
        this.color = color;
    }

    public string getColor()
    {
        return color;
    }
    public abstract double Area();
}
class Rectangle : Shape
{
    int Length;
    int Width;
    public Rectangle(int Length, int Width, string color)
    {
        this.Length = Length;
        this.Width = Width;

        setColor(color);
    }
    public override double Area()
    {
        return Length * Width;
    }
    public void displayArea()
    {
        Console.WriteLine("Color: " + getColor());
        Console.WriteLine("Length: " + Length);
        Console.WriteLine("Width: " + Width);
        Console.WriteLine("Area: " + Area());
    }
}
class TestDemo
{
    static void Main()
    {
        Rectangle r1 = new Rectangle(10, 5, "Red");

        r1.displayArea();
    }
}
