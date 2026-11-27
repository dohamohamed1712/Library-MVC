using System.ComponentModel.DataAnnotations;
using Library.MVC.Models.Common;
using Library.MVC.Models.Queries;
using Library.MVC.Validation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Library.MVC.Models.ViewModels;

public class BookListItemViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Isbn { get; set; }
    public int? PublishedYear { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string PublisherName { get; set; } = string.Empty;
    public string ShelfCode { get; set; } = string.Empty;
    public string Authors { get; set; } = string.Empty;
    public string? CoverImagePath { get; set; }
    public bool IsAvailable { get; set; }

    /// <summary>Initials used when a book has no cover image.</summary>
    public string Initials
    {
        get
        {
            var words = Title.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return words.Length switch
            {
                0 => "?",
                1 => words[0][..1].ToUpperInvariant(),
                _ => (words[0][..1] + words[1][..1]).ToUpperInvariant()
            };
        }
    }
}

public class BookDetailsViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Isbn { get; set; }
    public string? Description { get; set; }
    public int? PublishedYear { get; set; }
    public int? Pages { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string PublisherName { get; set; } = string.Empty;
    public string ShelfCode { get; set; } = string.Empty;
    public string? CoverImagePath { get; set; }
    public bool IsAvailable { get; set; }
    public List<string> Authors { get; set; } = new();
    public int TimesBorrowed { get; set; }
    public bool IsBorrowedByCurrentUser { get; set; }
    public List<BookListItemViewModel> RelatedBooks { get; set; } = new();
}

public class BookFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(150, MinimumLength = 2)]
    [Display(Name = "Title")]
    public string Title { get; set; } = string.Empty;

    [Isbn]
    [Display(Name = "ISBN")]
    public string? Isbn { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(1450, 2100, ErrorMessage = "Published year must be between 1450 and 2100.")]
    [Display(Name = "Published year")]
    public int? PublishedYear { get; set; }

    [Range(1, 10000)]
    public int? Pages { get; set; }

    [Required(ErrorMessage = "Choose a category.")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Choose a publisher.")]
    [Display(Name = "Publisher")]
    public int PublisherId { get; set; }

    [Required(ErrorMessage = "Choose a shelf.")]
    [Display(Name = "Shelf")]
    public string ShelfCode { get; set; } = string.Empty;

    [Display(Name = "Authors")]
    public List<int> AuthorIds { get; set; } = new();

    [Display(Name = "Available for borrowing")]
    public bool IsAvailable { get; set; } = true;

    [Display(Name = "Cover image")]
    public IFormFile? CoverImage { get; set; }

    public string? ExistingCoverPath { get; set; }

    public IEnumerable<SelectListItem> CategoryOptions { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> PublisherOptions { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> ShelfOptions { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> AuthorOptions { get; set; } = new List<SelectListItem>();
}

public class BookIndexViewModel
{
    public BookQuery Query { get; set; } = new();
    public PaginatedList<BookListItemViewModel> Books { get; set; } = new(Array.Empty<BookListItemViewModel>(), 0, 1, 6);
    public IEnumerable<SelectListItem> CategoryOptions { get; set; } = new List<SelectListItem>();
    public IEnumerable<SelectListItem> AuthorOptions { get; set; } = new List<SelectListItem>();
    public int TotalBooks { get; set; }
}
