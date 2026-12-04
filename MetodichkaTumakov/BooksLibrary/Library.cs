namespace MetodichkaTumakov
{
    public class Library
    {
        private List<Book> _books;
        public Library()
        {
            _books = new List<Book>();
        }

        public delegate int ComparyObject(Book book1, Book book2);

        public int CompareByName(Book book1, Book book2)
        {
            return string.Compare(book1.Name, book2.Name);
        }

        public int CompareByAuthor(Book book1, Book book2)
        {
            return string.Compare(book1.Author, book2.Author);
        }

        public int CompareByPublishingHaus(Book book1, Book book2)
        {
            return string.Compare(book1.PublishingHaus, book2.PublishingHaus);
        }

        public void AddBooks(params Book[] books)
        {
            foreach (Book book in books)
            {
                _books.Add(book);
            }
        }

        public void Sort(ComparyObject comparison)
        {
            _books.Sort(new Comparison<Book>(comparison));
        }

        public void PrintAll()
        {
            foreach (Book book in _books)
            {
                Console.WriteLine(book.Print());
            }
        }
    }
}
