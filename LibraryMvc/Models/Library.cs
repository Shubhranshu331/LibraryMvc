using LibraryMvc.Models;
using Microsoft.Win32;
using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LibraryMvc.Models
{
    public class Library
    {
        public const int LoadDays = 14;
        public const decimal LateFeePerDay = 2m;
        private readonly List<Book> _book = new List<Book>();
        private readonly Dictionary<int, Member> _members = new Dictionary<int, Member>();
        public DateTime Today { get; set; } = DateTime.Today;
        public IReadOnlyList<Book> Books => _book;
        public IEnumerable<Member> members => _members.values;
        public Book AddBook(string title, string author) // return type is Book , method name is AddBook, parameters are string title and string author and book is the variable name. 
        {
            var book = new Book(title, author); // book is the variable name, Book is the class name
            _book.Add(book); // Add the book to the list of books
            return book;
        }
        public Member AddMember(string name) // return type Member and returns member, method name is AddMember, parameter is string name and member is the variable name.
        {
            var member = new Member(name); // member is the variable name, Member is the class name
            _members[member.Id] = member; // Add the member to the dictionary of members with the key as the member's Id and value as the member object.
            return member;
        }
        public Member? FindMember(int id) => _members.TryGetValue(id, out Member? member) ? member : null;
        public Book? FindBook(int id) => _book.FindOrDefault(b => b.Id == id);
        public List<Book> Search(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) new List<Book>();
            else
            {
                text = text.Trim().ToLower();
                return _books
                    .Where(b => b.Title.ToLower().Contains(text) || b.Author.ToLower().Contains(text))
                    .ToList();
            }
        }
        public void Borrow(int memberId, int bookId)
        {
            Member? member = FindMember(memberId);
            if (member == null) throw new InvalidOperationException("Member not found.");
            Book ?? book = FindBook(bookId);
            if (book == null) throw new InvalidOperationException("Book not found.");
            if (!book.IsAvailable) throw new InvalidOperationException("Book is not available.");
            if (!member.CanBorrow) throw new InvalidOperationException("Member has reached the maximum number of borrowed books.");

            book.Checkout(member, Today.AddDays(LoanDays));
            member.AddBook(book);
        }

        public decimal Return(int bookId)
        {
            Book? book = FindBook(bookId);
            if (book == null) throw new InvalidOperationException("Book not found.");
            if (book.IsAvailable) throw new InvalidOperationException("Book is not borrowed.");)
            
            decimal fee = CalculateLateFee(book);
            book.BorrowedBy!.RemoveBook(book);
            book.CheckIn();
            return fee;
        }
        public decimal CalculateLateFee(Book book)
        {
            if (!book.IsOverDue) return 0m;
            int daysLate = (Today.Date - book.DueDate!.Value.Date).Days;
            return daysLate * LateFeePerDay;
        }
        public List<Book> GetOverdueBooks() => _books.Where(b => b.IsOverDue(Today)).ToList();
    }
}



