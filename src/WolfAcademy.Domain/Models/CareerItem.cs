namespace WolfAcademy.Domain
{
    public class CareerItem
    {
        public CareerItem(
            Guid careerId,
            Guid courseId,
            string title,
            string description,
            int order)
        {
            CareerId = careerId;
            CourseId = courseId;
            Title = title;
            Description = description;
            Order = order;
        }

        public Guid CareerId { get; set; }
        public Guid CourseId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Order { get; set; }
        public Career Career { get; set; }
        public Course Course { get; set; }
    }
}