namespace UnitedEnergy.ViewModels
{
    /// <summary>Title block at the top of every inner page.</summary>
    public class PageHead
    {
        public PageHead(string title, string lead, string image = null, string imageAlt = "")
        {
            Title = title;
            Lead = lead;
            Image = image;
            ImageAlt = imageAlt;
        }

        public string Title { get; }
        public string Lead { get; }
        public string Image { get; }
        public string ImageAlt { get; }
    }
}
