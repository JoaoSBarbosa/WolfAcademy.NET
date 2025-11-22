namespace WolfAcademy.Domain
{
    public class Category : Base
    {


        public Category(string title, string url, string summary, int order, string description, bool feature) : base(title, url)
        {
            Title = title;
            Url = url;
            Summary = summary;
            Order = order;
            Description = description;
            Feature = feature;
        }

        public string Summary { get; set; }
        public int Order { get; set; }
        public string Description { get; set; }
        public bool Feature { get; set; }

    }
}