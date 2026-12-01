

namespace LibraryMvc.Models
{
    public class Book // have details about the book and the borrower as well 
    {
        private static int _nextId = 0; // shared counter so every book has its id 
        public int Id { get; } // read only as no body can chnage these after book is created
        //public string Title { get; } // same as above
        public string Title { get; private set; } // same as above
        //public string Author { get; } // same as above
        public string Author { get; private set; } // same as above
        // this class only keeps data safe about who has borrowed it 
        public Member? BorrowedBy { get; private set; }
        public DateTime? DueDate { get; private set; }

        // a boo is available when noone holds it 
        public bool IsAvailable => BorrowedBy == null;

        public Book(string title, string author)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title required");
            if (string.IsNullOrWhiteSpace(author))
                throw new ArgumentException("author required");

            Id = Interlocked.Increment(ref _nextId);
            Title= title.Trim();
            Author = author.Trim();
        }


        internal void Update(string title, string author)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title required.");
            if (string.IsNullOrWhiteSpace(author)) throw new ArgumentException("author required.");

            Title = title.Trim();
            Author = author.Trim();
        }

        public bool IsOverDue(DateTime today) => DueDate.HasValue && today.Date > DueDate.Value.Date;

        internal void Checkout(Member member, DateTime dueDate)
        {
            BorrowedBy = member;
            DueDate = dueDate;
        }
        // Checks the borrower so that the book is Available again.
        internal void CheckIn()
        {
            BorrowedBy = null;
            DueDate = null;
        }
    }
}
