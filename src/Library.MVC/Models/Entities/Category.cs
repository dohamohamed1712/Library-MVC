using System.ComponentModel.DataAnnotations;

namespace Library.MVC.Models.Entities;

public class Category : BaseEntity
{
    [Required, StringLength(50)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Book> Books { get; set; } = new List<Book>();
}
