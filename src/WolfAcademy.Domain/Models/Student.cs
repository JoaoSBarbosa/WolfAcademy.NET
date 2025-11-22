namespace WolfAcademy.Domain
{

    public class Student
    {
        public Student(
            string name,
            string email,
            string documents,
            DateTime birthDate,
            DateTime createDate)
        {
            Id = Guid.NewGuid();
            Name = name;
            Email = email;
            Documents = documents;
            BirthDate = birthDate;
            CreateDate = createDate;
        }

        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Documents { get; set; }
        public DateTime BirthDate { get; set; }
        public DateTime CreateDate { get; set; }
    }
}