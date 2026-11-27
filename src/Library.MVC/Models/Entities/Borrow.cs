namespace Library.MVC.Models.Entities;

public class Borrow : BaseEntity
{
    public int BookId { get; set; }
    public Book? Book { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public DateTime BorrowedAt { get; set; } = DateTime.UtcNow;
    public DateTime DueDate { get; set; }
    public DateTime? ReturnedAt { get; set; }

    /// <summary>Late fee charged when the book comes back after the due date.</summary>
    public decimal Fee { get; set; }

    public bool IsReturned => ReturnedAt.HasValue;

    public bool IsOverdue => !IsReturned && DueDate.Date < DateTime.UtcNow.Date;

    public int DaysLate => IsReturned || !IsOverdue
        ? 0
        : (DateTime.UtcNow.Date - DueDate.Date).Days;
}
