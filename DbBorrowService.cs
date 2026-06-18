namespace App.Core.Models
{
    public enum BorrowStatus
    {
        Borrowed,
        Returned,
        Overdue
    }

    public class BorrowRecord
    {
        public string Id             { get; set; } = "";
        public string BookId         { get; set; } = "";
        public string MemberId       { get; set; } = "";
        public DateTime BorrowDate   { get; set; } = DateTime.Now;
        public DateTime DueDate      { get; set; } = DateTime.Now.AddDays(14);
        public DateTime? ReturnDate  { get; set; } = null;
        public BorrowStatus Status   { get; set; } = BorrowStatus.Borrowed;

        // Populated by JOIN in SQL — not stored directly
        public string BookTitle      { get; set; } = "";
        public string MemberName     { get; set; } = "";

        public bool IsOverdue => Status == BorrowStatus.Borrowed && DateTime.Now > DueDate;
    }
}
