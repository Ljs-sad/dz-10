namespace MetodichkaTumakov
{
    public class Book
    {
        public string Name { get; set; }
        public string Author { get; set; }
        public string PublishingHaus { get; set; }

        public Book(string name, string author, string publishingHaus)
        {
            Name = name;
            Author = author;
            PublishingHaus = publishingHaus;
        }

        public void Print()
        {
            Console.WriteLine($"Название книги: {Name}\nАвтор: {Author}\nИздательство: {PublishingHaus}");
        }
    }
}
