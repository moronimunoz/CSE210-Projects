
using System;

public class Square : Shape
{
    private double _side;

    public Square(string color, double side) : base(color)
    {
        _side = side;
    }

    public override string GetArea()
    {
        double area = _side * _side;
        return $"Area of the square: {area}";
    }
}
