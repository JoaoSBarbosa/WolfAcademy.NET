namespace WolfAcademy.Domain
{
    public class Author : Base
    {
        public Author(
            string name,
            string image,
            string bio,
            string title,
            string url,
            string email) : base(title, url)
        {
            Name = name;
            Image = image;
            Bio = bio;
            Email = email;
        }

        public string Name { get; set; }
        public string Image { get; set; }
        public string Bio { get; set; }
        public string Email { get; set; }

        public override string ToString()
        {
            return
            $@"
            🆔 ID: {Id}
            🏷️ Título: {Title}
            🔗 URL: {Url}
            🔗 E-MAIL: {Email}
            ----------------------------------------------";
        }
    }
}