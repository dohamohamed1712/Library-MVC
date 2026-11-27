namespace Library.MVC.Models.Entities;

/// <summary>Base type for every persisted entity in the library domain.</summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
}
