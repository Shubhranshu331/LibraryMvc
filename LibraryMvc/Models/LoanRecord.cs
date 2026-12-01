namespace LibraryMvc.Models
{
    public class LoanRecord
    {
        public int BookId { get; }
        public string MemberName { get; }
        public DateTime BorrowedOn { get; }
        public DateTime DueDate { get; }
        public DateTime? ReturnedOn { get; internal set; }
        public decimal LateFee { get; internal set; }

        public LoanRecord(int bookId, string memberName, DateTime borrowedOn, DateTime dueDate)
        {
            BookId = bookId;
            MemberName = memberName;
            BorrowedOn = borrowedOn.Date;
            DueDate = dueDate.Date;
        }
    }
}
