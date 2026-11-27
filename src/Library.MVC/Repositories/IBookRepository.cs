using Library.MVC.Models.Entities;
using Library.MVC.Models.Queries;

namespace Library.MVC.Repositories;

public interface IBookRepository
{
    Task<(IReadOnlyList<Book> Items, int TotalCount)> SearchAsync(BookQuery query);

    Task<Book?> GetDetailsAsync(int id);

    Task<IReadOnlyList<Book>> GetFeaturedAsync(int count);

    Task<IReadOnlyList<Book>> GetRelatedAsync(int categoryId, int excludeBookId, int count);

    Task<IReadOnlyList<Book>> SearchTitlesAsync(string term, int count);
}
