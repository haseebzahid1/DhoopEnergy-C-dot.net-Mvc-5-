namespace UnitedEnergy.Models
{
    /// <summary>One guide. Its text is the partial view Views/Blog/Posts/{Slug}.cshtml.</summary>
    public class BlogPost
    {
        public string Slug { get; set; }
        public string Title { get; set; }
        public string Summary { get; set; }
        public string Topic { get; set; }
        public string Image { get; set; }
        public string ImageAlt { get; set; }
        public int ReadMinutes { get; set; }
    }
}
