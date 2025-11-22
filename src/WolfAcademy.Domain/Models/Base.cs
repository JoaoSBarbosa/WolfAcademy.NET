namespace WolfAcademy.Domain
{
    public abstract class Base
    {
        protected Base(string title, string url)
        {
            Id = Guid.NewGuid();
            Title = title;
            Url = url;
        }

        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }


        public override string ToString()
        {
            return
            $@"
            🆔 ID: {Id}
            🏷️ Título: {Title}
            🔗 URL: {Url}
            ----------------------------------------------";
        }
    }
}