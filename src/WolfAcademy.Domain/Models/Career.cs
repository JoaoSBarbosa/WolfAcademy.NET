namespace WolfAcademy.Domain
{
    public class Career : Base
    {
        public Career(
            string title,
            string url,
            string summary,
            int durationInMinutes,
            bool active,
            bool feature,
            string tags
            ) : base(title, url)
        {
            Summary = summary;
            DurationInMinutes = durationInMinutes;
            Active = active;
            Feature = feature;
            Tags = tags;
        }

        public string Summary { get; set; }
        public int DurationInMinutes { get; set; }
        public bool Active { get; set; }
        public bool Feature { get; set; }
        public string Tags { get; set; }
    }
}