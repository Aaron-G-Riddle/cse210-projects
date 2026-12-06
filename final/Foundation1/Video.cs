class Video
{
    private string _title;
    private string _author;
    private double _length;
    private List<Comment> _comments = new List<Comment>();
    public Video(string title, string author, double length)
    {
        _title = title;
        _author = author;
        _length = length;
    }
    public string MakeVideo()
    {
        return $"Title: {_title}, Author: {_author}, Length: {_length}, Comments: {CountComments()}";
    }
    public void DisplayVideos(List<Video> videos)
    {
        foreach (Video vid in videos)
        {
            Console.WriteLine(vid.MakeVideo());
            foreach(Comment comment in vid._comments)
            {
                Console.WriteLine(comment.DisplayComment());
            }
        }
    }
        public void CreateComment(string name, string comment)
    {
        Comment com = new Comment(name, comment);
        _comments.Add(com);
    }
    public int CountComments()
    {
        return _comments.Count;
        // int tot_com = 0;
        // for(int i = 0; i < _comments.Count; i++)
        // {
        //     tot_com++;
        // }
        // return tot_com;
    }
}