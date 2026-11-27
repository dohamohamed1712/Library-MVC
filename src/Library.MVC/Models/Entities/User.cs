using System.ComponentModel.DataAnnotations;

namespace Library.MVC.Models.Entities;

public class User : BaseEntity
{
    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(150), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Role { get; set; } = Roles.Member;

    public DateTime MembershipDate { get; set; } = DateTime.UtcNow;

    public ICollection<Borrow> Borrows { get; set; } = new List<Borrow>();
}

public static class Roles
{
    public const string Admin = "Admin";
    public const string Member = "Member";
}
