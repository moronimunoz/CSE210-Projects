
using System;

public class Rectangle : Shape
{
    private double _length;
    private double _width;

    public Rectangle(string color, double length, double width) : base(color)
    {
        _length = length;
        _width = width;
    }

    public override string GetArea()
    {
        double area = _length * _width;
        return $"Area of the rectangle: {area}";
    }
}

