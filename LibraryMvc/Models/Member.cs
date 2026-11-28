namespace LibraryMvc.Models
{
    public class Member
    {
        private static _nextId = 1001;
        private readonly List<Book> _borrowed = new List<Book>();
        public const int MaxBooks = 3;
        public int Id { get; }
        public string Name { get; }
        public IReadOnlyList<Book> Borrowed => _borrowed;
        public bool CanBorrow => _borrowed.Count < MaxBooks;
        public Member(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Member name is required.");
            Id = _nextId++;
            name = name.Trim();
        }
        internal void AddBook(Book book) => _borrowed.Add(book);
        internal void RemoveBook(Book book) => _borrowed.Remove(book);
    }
}
