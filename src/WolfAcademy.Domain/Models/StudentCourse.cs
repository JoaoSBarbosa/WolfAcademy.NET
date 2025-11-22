namespace WolfAcademy.Domain
{

    public class StudentCourse
    {
        public StudentCourse(
            Guid courseId,
            Guid studentId,
            int progress,
            bool favorite,
             DateTime startDate,
              DateTime lastUpdateDate)
        {
            CourseId = courseId;
            StudentId = studentId;
            Progress = progress;
            Favorite = favorite;
            StartDate = startDate;
            LastUpdateDate = lastUpdateDate;
        }

        public Guid CourseId { get; set; }
        public Guid StudentId { get; set; }
        public int Progress { get; set; }
        public bool Favorite { get; set; }
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime LastUpdateDate { get; set; } = DateTime.UtcNow;

        public override string ToString()
        {
            return
                $@"StudentId: {StudentId}
                CourseId: {CourseId}
                Progress: {Progress}%
                Favorite: {(Favorite ? "Sim" : "Não")}
                Start: {StartDate:u}
                LastUpdate: {LastUpdateDate:u}"
                ;
        }


    }
}