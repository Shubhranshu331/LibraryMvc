namespace LibraryMvc.Models
{
    public class LoanRecord
    {
        public int BookId { get; }
        public int MemberId { get; }
        public string BookTitle { get; }
        public string MemberName { get; }
        public DateTime BorrowedOn { get; }
        public DateTime DueDate { get; }
        public DateTime? ReturnedOn { get; internal set; }
        public decimal LateFee { get; internal set; }

        //public LoanRecord(int bookId, string memberName, DateTime borrowedOn, DateTime dueDate)
        //{
        //    BookId = bookId;
        //    MemberName = memberName;
        //    BorrowedOn = borrowedOn.Date;
        //    DueDate = dueDate.Date;
        //}

        public LoanRecord(int bookId, string bookTitle, int memberId, string memberName, DateTime borrowedOn, DateTime dueDate)
        {
            BookId = bookId;
            BookTitle = bookTitle;
            MemberId = memberId;
            MemberName = memberName;
            BorrowedOn = borrowedOn.Data;
            DueDate = dueDate.Date;
        }
    }
}
