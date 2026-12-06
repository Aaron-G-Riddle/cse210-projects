using System;

class Program
{
    static void Main(string[] args)
    {
        List<Video> _videos = new List<Video>();

        Video video1 = new Video("How to code in C#", "Gary Godderidge", 80);
        video1.CreateComment("Aaron Riddle", "Very helpful!");
        video1.CreateComment("John Doe", "I'm still confused, I don't think coding is for me");
        video1.CreateComment("Amy James", "Thank you! This makes sense now!");
        _videos.Add(video1);

        Video video2 = new Video("Top 10 Grad Schools", "Jeff Benson", 320);
        video2.CreateComment("Paul Simmons", "#8 was interesting!");
        video2.CreateComment("Quinton Stevens", "This helped me figure out what school I want to attend!");
        video2.CreateComment("Samantha Heron", "I didn't know about some of these schools.");
        _videos.Add(video2);

        Video video3 = new Video("The Story of The Restoration", "The Church of Jesus Christ of Latter-Day Saints", 580);
        video3.CreateComment("Aaron Riddle", "Love this story and testimony!");
        video3.CreateComment("Brian Ryan", "I want to learn more!");
        video3.CreateComment("Peter Carlson", "I didn't know about Joseph's questions.");
        _videos.Add(video3);

        video1.DisplayVideos(_videos);
    }
}