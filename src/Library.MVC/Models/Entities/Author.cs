using System.ComponentModel.DataAnnotations;

namespace Library.MVC.Models.Entities;

public class Author : BaseEntity
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Bio { get; set; }

    [Range(1000, 2100)]
    public int? BirthYear { get; set; }

    public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
}
