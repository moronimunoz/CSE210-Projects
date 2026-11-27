using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> _videos = new List<Video>();

        Video video0 = new Video("I code this project today or buy a bugatti to someone", "Mr. Beast", 3600);
        Comment comment00 = new Comment("Bruno", "Bro chose the hardest side quest 💀");
        Comment comment01 = new Comment("Pedro", "Imagine getting a Bugatti because someone forgot a semicolon");
        Comment comment02 = new Comment("Andres", "Faaaa! The compiler is about to become a millionaire 😭");


        Video video1 = new Video("I created a way to farm 1000 chickens in my backyard using this invention.", "Mark Rober", 7200);
        Comment comment10 = new Comment("Francis", "Bro created the KFC final boss 💀");
        Comment comment11 = new Comment("Ana", "The chickens are about to start a revolution");
        Comment comment12 = new Comment("Jasmin", "Imagine being chicken number 1000 😭");


        Video video2 = new Video("My first video: I made the oven explode", "Vector", 600);
        Comment comment20 = new Comment("Arnold", "Bro unlocked the fire department DLC");
        Comment comment21 = new Comment("John", "Mom said don't play with the oven 💀");
        Comment comment22 = new Comment("Brent", "The recipe said preheat, not detonate 😭");


        _videos.Add(video0);
        _videos.Add(video1);
        _videos.Add(video2);

        video0.AddComment(comment00);
        video0.AddComment(comment01);
        video0.AddComment(comment02);

        video1.AddComment(comment10);
        video1.AddComment(comment11);
        video1.AddComment(comment12);

        video2.AddComment(comment20);
        video2.AddComment(comment21);
        video2.AddComment(comment22);

        foreach (Video video in _videos)
        {
            video.Display();

            int num = video.GetCommentCount();
            Console.WriteLine($"This Video has {num} comments");

            video.DisplayComments();
        }
    }
}