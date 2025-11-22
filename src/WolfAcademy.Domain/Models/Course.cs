namespace WolfAcademy.Domain
{
    public class Course : Base
    {
        public Course(
            string title,
            string url,
            string tag,
            string tags,
            string summary,
            int level,
            int durationInMinutes,
            DateTime createDate,
            DateTime lastUpdateDate,
            bool free,
            bool feature,
            Guid authorId,
            Guid categoryId,
            Author author,
            Category category) : base(title, url)
        {
            Tag = tag;
            Tags = tags;
            Summary = summary;
            Level = level;
            DurationInMinutes = durationInMinutes;
            CreateDate = createDate;
            LastUpdateDate = lastUpdateDate;
            Free = free;
            Feature = feature;
            AuthorId = authorId;
            CategoryId = categoryId;
            Author = author;
            Category = category;
        }

        public string Tag { get; set; }
        public string Tags { get; set; }
        public string Summary { get; set; }
        public int Level { get; set; }
        public int DurationInMinutes { get; set; }

        public DateTime CreateDate { get; set; }
        public DateTime LastUpdateDate { get; set; }
        public bool Free { get; set; }
        public bool Feature { get; set; }

        public Guid AuthorId { get; set; }
        public Guid CategoryId { get; set; }
        public Author Author { get; set; }
        public Category Category { get; set; }

    }
}