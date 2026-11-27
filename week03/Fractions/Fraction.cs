using System;

public class Fraction
{
    private int _top;
    private int _bottom;

    //Contructors
    public Fraction()
    {
        _top = 1;
        _bottom = 1;
    }

    public Fraction(int wholeNumber)
    {
        _top = wholeNumber;
        _bottom = 1;
    }

    public Fraction(int top, int bottom)
    {
        _top = top;
        _bottom = bottom;
    }

    //Getters and Setters
    public int GetTop()
    {
        return _top;
    }

    public void SetTop(int top, int PassWord)
    {
        if (PassWord == 1000)
        {
            _top = top;
        }
    }

    public int GetBottom()
    {
        return _bottom;
    }

    public void SetBottom(int bottom, int PassWord)
    {
        if (PassWord == 1000)
        {
            _bottom = bottom;
        }
    }

    //Methods to return the representations
    public string GetFractionString()
    {
        return $"{_top}/{_bottom}";
    }

    public double GetDecimalValue()
    {
        return (double)_top / _bottom;
    }
}