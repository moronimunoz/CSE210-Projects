using System;

public class Comment
{
    private string _name;
    private string _comment;

    //Contructors
    public Comment(string name, string comment)
    {
        _name = name;
        _comment = comment;
    }

    //Methods to return the representations
    public void Display()
    {
        Console.WriteLine($"{_name}: {_comment}");
    }

}