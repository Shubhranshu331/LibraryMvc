

namespace LibraryMvc.Models
{
    public class Library
    {
        public const int LoanDays = 14;
        public const decimal LateFeePerDay = 2m;
        private readonly List<Book> _books = new List<Book>();
        private readonly Dictionary<int, Member> _members = new Dictionary<int, Member>();

        private readonly object _lock = new object();
        private int _skippedDays;

        private readonly List<LoanRecord> _history = new List<LoanRecord>();

        public DateTime Today => DateTime.Today.AddDays(_skippedDays);

        public IReadOnlyList<Book> Books
        {
            get { lock (_lock) { return _books.ToList(); } }
        }

        public IEnumerable<Member> Members
        {
            get { lock (_lock) { return _members.Values.ToList(); } }
        }

        public void SkipDays(int days)
        {
            lock (_lock) { _skippedDays += days; } 
        }

        public Book AddBook(string title, string author) // return type is Book , method name is AddBook, parameters are string title and string author and book is the variable name. 
        {
            var book = new Book(title, author); // book is the variable name, Book is the class name
            lock (_lock) { _books.Add(book); } // Add the book to the list of books
            return book;
        }
        public Member AddMember(string name) // return type Member and returns member, method name is AddMember, parameter is string name and member is the variable name.
        {
            var member = new Member(name); // member is the variable name, Member is the class name
            lock (_lock) { _members[member.Id] = member; } // Add the member to the dictionary of members with the key as the member's Id and value as the member object.
            return member;
        }
        
        public Member? FindMember(int id)
        {
            lock (_lock) { return _members.TryGetValue(id, out Member? member) ? member : null; }
        }

        public Book? FindBook(int id)
        {
            lock (_lock) { return _books.FirstOrDefault(b => b.Id == id); }
        }
        public List<Book> Search(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return new List<Book>();

            text = text.Trim();
            lock (_lock)
            {
                return _books
                    .Where(b => b.Title.Contains(text, StringComparison.OrdinalIgnoreCase) || b.Author.Contains(text, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
        }
        //public void Borrow(int memberId, int bookId)
        //{
        //    Member? member = FindMember(memberId);
        //    if (member == null) throw new InvalidOperationException("Member not found.");
        //    Book? book = FindBook(bookId);
        //    if (book == null) throw new InvalidOperationException("Book not found.");
        //    if (!book.IsAvailable) throw new InvalidOperationException("Book is not available.");
        //    if (!member.CanBorrow) throw new InvalidOperationException("Member has reached the maximum number of borrowed books.");

        //    book.Checkout(member, Today.AddDays(LoanDays));
        //    member.AddBook(book);
        //}

        public void Borrow(int memberId, int bookId)
        {
            lock (_lock)
            {
                Member? member = FindMember(memberId);
                if (member == null) throw new InvalidOperationException("Member not found.");
                Book? book = FindBook(bookId);
                if (book == null) throw new InvalidOperationException("Book not found.");
                if (!book.IsAvailable) throw new InvalidOperationException("Book is not available.");

                if (!member.CanBorrow) throw new InvalidOperationException("Member has reached the maximum number of borrowed books.");
                book.Checkout(member, Today.AddDays(LoanDays));
                member.AddBook(book);

                //_history.Add(new LoanRecord(book.Id, member.Name, Today, book.DueDate!.Value));
                _history.Add(new LoanRecord(book.Id, book.Title, member.Id, member.Name, Today, book.DueDate!.Value));
            }
        }

        //public decimal Return(int bookId)
        //{
        //    Book? book = FindBook(bookId);
        //    if (book == null) throw new InvalidOperationException("Book not found.");
        //    if (book.IsAvailable) throw new InvalidOperationException("Book is not borrowed.");
            
        //    decimal fee = CalculateLateFee(book);
        //    book.BorrowedBy!.RemoveBook(book);
        //    book.CheckIn();
        //    return fee;
        //}

        public decimal Return(int bookId)
        {
            lock (_lock)
            {
                Book? book = FindBook(bookId);
                if (book == null) throw new InvalidOperationException("Book not found.");
                if (book.IsAvailable) throw new InvalidOperationException("Book is not borrowed.");

                decimal fee = CalculateLateFee(book);

                LoanRecord? record = _history.LastOrDefault(r => r.BookId == book.Id && r.ReturnedOn == null);
                if (record != null)
                {
                    record.ReturnedOn = Today;
                    record.LateFee = fee;
                }

                book.BorrowedBy!.RemoveBook(book);
                book.CheckIn();
                return fee;
            }
        }
        public decimal CalculateLateFee(Book book)
        {
            if (!book.IsOverDue(Today)) return 0m;
            int daysLate = (Today.Date - book.DueDate!.Value.Date).Days;
            return daysLate * LateFeePerDay;
        }
        //public List<Book> GetOverdueBooks() => _books.Where(b => b.IsOverDue(Today)).ToList();
        public List<Book> GetOverdueBooks()
        {
            lock (_lock) { return _books.Where(b => b.IsOverDue(Today)).ToList(); }
        }

        public void RemoveBook(int bookId)
        {
            lock (_lock)
            {
                Book? book = FindBook(bookId);
                if (book == null) throw new InvalidOperationException("Book not found.");
                if (!book.IsAvailable) throw new InvalidOperationException("Cannot delete a book that is currently borrowed.");

                _books.Remove(book);
            }
        }

        public void UpdateBook(int bookId, string title, string author)
        {
            lock (_lock)
            {
                Book? book = FindBook(bookId);
                if (book == null) throw new InvalidOperationException("Book not found.");

                book.Update(title, author);
            }
        }

        public List<LoanRecord> GetHistory(int bookId)
        {
            lock (_lock)
            {
                return _history.Where(r => r.BookId == bookId).Reverse().ToList();
            }
        }

        public List<LoanRecord> GetMemberHistory(int memberId)
        {
            lock (_lock)
            {
                return _history.Where(r => r.MemberId == memberId).Reverse().ToList();
            }
        }
    }
}



