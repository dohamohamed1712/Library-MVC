using System.ComponentModel.DataAnnotations;

namespace Library.MVC.Models.Entities;

public class Publisher : BaseEntity
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Book> Books { get; set; } = new List<Book>();
}
