
using System;

public class Circle : Shape
{
    private double _radius;

    public Circle(string color, double radius) : base(color)
    {
        _radius = radius;
    }

    public override string GetArea()
    {
        double area = Math.Round(Math.PI * _radius * _radius, 2);
        return $"Area of the circle: {area:F2}";
    }
}
