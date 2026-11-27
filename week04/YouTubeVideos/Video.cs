using System;
using System.Collections.Generic;

public class Video
{
    private string _title;
    private string _author;
    private int _length;
    private List<Comment> _comment = new List<Comment>();

    //Contructors
    public Video(string title, string author, int length)
    {
        _title = title;
        _author = author;
        _length = length;
    }

    //Methods to return the representations
    public void Display()
    {
        Console.WriteLine($"\n\n'{_title}'\n{_author} - {_length} seg.\n");
    }

    public void AddComment(Comment comment)
    {
        _comment.Add(comment);
    }

    public int GetCommentCount()
    {
        return _comment.Count;
    }

    public void DisplayComments()
    {
        foreach (Comment comment in _comment)
        {
            comment.Display();
        }
    }

}