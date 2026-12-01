namespace LibraryMvc.Models
{
    public class Member
    {
        private static int _nextId = 1000;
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
            Id = Interlocked.Increment(ref _nextId);
            Name = name.Trim();
        }
        internal void AddBook(Book book) => _borrowed.Add(book);
        internal void RemoveBook(Book book) => _borrowed.Remove(book);
    }
}
