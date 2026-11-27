namespace Library.MVC.Models.Queries;

/// <summary>Everything the books index page can filter, sort and page by.</summary>
public class BookQuery
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public int? AuthorId { get; set; }
    public bool OnlyAvailable { get; set; }
    public string Sort { get; set; } = "title_asc";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 6;

    public BookQuery Normalized()
    {
        Page = Page < 1 ? 1 : Page;
        PageSize = PageSize is < 3 or > 48 ? 6 : PageSize;
        Search = string.IsNullOrWhiteSpace(Search) ? null : Search.Trim();
        return this;
    }
}
