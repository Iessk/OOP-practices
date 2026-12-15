using System;

// abstact class
public abstract class Shape
{
    public string Name { get; set; }

    // abstract method (needs to be implemented in the inheritence)
    public abstract double CalculateArea();

    public void PrintName()
    {
        Console.WriteLine($"Shape: {Name}");
    }
}

public class Circle : Shape
{
    public double Radius { get; set; }

    public override double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }
}

public class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public override double CalculateArea()
    {
        return Width * Height;
    }
}


public class Shapes
{
    public static void Main()
    {
        //Shape shape1 = new Shape(); you cant create an object from abstract classes

        Circle circle = new Circle();
        circle.Name = "Circle";
        circle.Radius = 5;
        circle.PrintName();
        Console.WriteLine($"Area: {circle.CalculateArea()}");

        Rectangle rectangle = new Rectangle();
        rectangle.Name = "Rectangle";
        rectangle.Width = 4;
        rectangle.Height = 6;
        rectangle.PrintName();
        Console.WriteLine($"Area: {rectangle.CalculateArea()}");
    }
}
