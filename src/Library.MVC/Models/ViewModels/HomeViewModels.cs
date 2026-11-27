using Library.MVC.Models.Entities;
using Library.MVC.Models.ViewModels;

namespace Library.MVC.Models.ViewModels;

public class HomeViewModel
{
    public int TotalBooks { get; set; }
    public int AvailableBooks { get; set; }
    public int TotalAuthors { get; set; }
    public int TotalMembers { get; set; }
    public int ActiveLoans { get; set; }
    public List<CategorySummaryViewModel> Categories { get; set; } = new();
    public List<BookListItemViewModel> FeaturedBooks { get; set; } = new();
    public List<BorrowListItemViewModel> MyLoans { get; set; } = new();
}

public class CategorySummaryViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int BookCount { get; set; }
    public string Icon { get; set; } = "bi-book";
}

public class BorrowListItemViewModel
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public string? CoverImagePath { get; set; }
    public string UserName { get; set; } = string.Empty;
    public DateTime BorrowedAt { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnedAt { get; set; }
    public decimal Fee { get; set; }
    public bool IsOverdue { get; set; }
    public int DaysLeft { get; set; }

    public string Status => ReturnedAt.HasValue
        ? "Returned"
        : IsOverdue ? "Overdue" : "On loan";

    public string StatusCss => ReturnedAt.HasValue
        ? "status-returned"
        : IsOverdue ? "status-overdue" : "status-active";
}

public class AuthorDetailsViewModel
{
    public Author Author { get; set; } = null!;
    public List<BookListItemViewModel> Books { get; set; } = new();
}
