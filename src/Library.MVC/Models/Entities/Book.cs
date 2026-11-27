using System.ComponentModel.DataAnnotations;

namespace Library.MVC.Models.Entities;

public class Book : BaseEntity
{
    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Isbn { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(1450, 2100)]
    public int? PublishedYear { get; set; }

    [Range(1, 10000)]
    public int? Pages { get; set; }

    /// <summary>Relative path under wwwroot, e.g. /uploads/covers/clean-code.jpg.</summary>
    [StringLength(260)]
    public string? CoverImagePath { get; set; }

    public bool IsAvailable { get; set; } = true;

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public int PublisherId { get; set; }
    public Publisher? Publisher { get; set; }

    [StringLength(10)]
    public string ShelfCode { get; set; } = string.Empty;
    public Shelf? Shelf { get; set; }

    public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
    public ICollection<Borrow> Borrows { get; set; } = new List<Borrow>();
}
