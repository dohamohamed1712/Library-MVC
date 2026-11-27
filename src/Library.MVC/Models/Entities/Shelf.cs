using System.ComponentModel.DataAnnotations;

namespace Library.MVC.Models.Entities;

public class Shelf
{
    /// <summary>Shelf code such as "A-01"; this is the primary key.</summary>
    [Key, StringLength(10)]
    public string Code { get; set; } = string.Empty;

    [Range(1, 20)]
    public int FloorNumber { get; set; }

    [StringLength(120)]
    public string? Description { get; set; }

    public ICollection<Book> Books { get; set; } = new List<Book>();
}
