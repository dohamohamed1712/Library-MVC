using Library.MVC.Data;
using Library.MVC.Models.Entities;
using Library.MVC.Models.Queries;
using Microsoft.EntityFrameworkCore;

namespace Library.MVC.Repositories;

public class BookRepository : IBookRepository
{
    private readonly LibraryDbContext _db;

    public BookRepository(LibraryDbContext db) => _db = db;

    private IQueryable<Book> BaseQuery() =>
        _db.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .Include(b => b.Publisher)
            .Include(b => b.Shelf)
            .Include(b => b.BookAuthors)
                .ThenInclude(ba => ba.Author)
            .AsSplitQuery();

    public async Task<(IReadOnlyList<Book> Items, int TotalCount)> SearchAsync(BookQuery query)
    {
        query.Normalized();

        var books = BaseQuery();

        if (query.Search is not null)
        {
            var term = $"%{query.Search}%";
            books = books.Where(b =>
                EF.Functions.Like(b.Title, term) ||
                (b.Isbn != null && EF.Functions.Like(b.Isbn, term)) ||
                b.BookAuthors.Any(ba => EF.Functions.Like(ba.Author.Name, term)) ||
                (b.Publisher != null && EF.Functions.Like(b.Publisher.Name, term)));
        }

        if (query.CategoryId is > 0)
            books = books.Where(b => b.CategoryId == query.CategoryId);

        if (query.AuthorId is > 0)
            books = books.Where(b => b.BookAuthors.Any(ba => ba.AuthorId == query.AuthorId));

        if (query.OnlyAvailable)
            books = books.Where(b => b.IsAvailable);

        books = query.Sort switch
        {
            "title_desc" => books.OrderByDescending(b => b.Title),
            "year_desc" => books.OrderByDescending(b => b.PublishedYear).ThenBy(b => b.Title),
            "year_asc" => books.OrderBy(b => b.PublishedYear).ThenBy(b => b.Title),
            "author" => books.OrderBy(b => b.BookAuthors.First().Author.Name).ThenBy(b => b.Title),
            _ => books.OrderBy(b => b.Title)
        };

        var total = await books.CountAsync();
        var items = await books
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return (items, total);
    }

    public Task<Book?> GetDetailsAsync(int id) =>
        _db.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .Include(b => b.Publisher)
            .Include(b => b.Shelf)
            .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
            .Include(b => b.Borrows)
            .AsSplitQuery()
            .FirstOrDefaultAsync(b => b.Id == id);

    public async Task<IReadOnlyList<Book>> GetFeaturedAsync(int count) =>
        await BaseQuery()
            .Where(b => b.IsAvailable)
            .OrderByDescending(b => b.Borrows.Count)
            .ThenBy(b => b.Title)
            .Take(count)
            .ToListAsync();

    public async Task<IReadOnlyList<Book>> GetRelatedAsync(int categoryId, int excludeBookId, int count) =>
        await BaseQuery()
            .Where(b => b.CategoryId == categoryId && b.Id != excludeBookId)
            .OrderByDescending(b => b.IsAvailable)
            .ThenBy(b => b.Title)
            .Take(count)
            .ToListAsync();

    public async Task<IReadOnlyList<Book>> SearchTitlesAsync(string term, int count) =>
        await BaseQuery()
            .Where(b => EF.Functions.Like(b.Title, $"%{term}%"))
            .OrderBy(b => b.Title)
            .Take(count)
            .ToListAsync();
}
