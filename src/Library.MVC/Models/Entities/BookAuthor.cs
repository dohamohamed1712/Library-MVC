namespace Library.MVC.Models.Entities;

/// <summary>Many-to-many join between books and authors.</summary>
public class BookAuthor
{
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;
}
