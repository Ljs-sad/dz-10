namespace MetodichkaTumakov
{
    public class Library
    {
        private List<Book> _books;
        public Library()
        {
            _books = new List<Book>();
        }

        public void AddBook(Book book)
        {
            _books.Add(book);
        }
    }
}
