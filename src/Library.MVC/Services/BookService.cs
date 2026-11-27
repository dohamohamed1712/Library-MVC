using AutoMapper;
using Library.MVC.Data;
using Library.MVC.Models.Common;
using Library.MVC.Models.Entities;
using Library.MVC.Models.Queries;
using Library.MVC.Models.ViewModels;
using Library.MVC.Repositories;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Library.MVC.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _books;
    private readonly LibraryDbContext _db;
    private readonly IMapper _mapper;
    private readonly IWebHostEnvironment _env;

    public BookService(IBookRepository books, LibraryDbContext db, IMapper mapper, IWebHostEnvironment env)
    {
        _books = books;
        _db = db;
        _mapper = mapper;
        _env = env;
    }

    public async Task<BookIndexViewModel> GetIndexAsync(BookQuery query)
    {
        query.Normalized();

        var (items, total) = await _books.SearchAsync(query);
        var mapped = _mapper.Map<List<BookListItemViewModel>>(items);

        return new BookIndexViewModel
        {
            Query = query,
            Books = new PaginatedList<BookListItemViewModel>(mapped, total, query.Page, query.PageSize),
            CategoryOptions = await CategoryOptionsAsync(query.CategoryId),
            AuthorOptions = await AuthorOptionsAsync(query.AuthorId),
            TotalBooks = await _db.Books.CountAsync()
        };
    }

    public async Task<BookDetailsViewModel?> GetDetailsAsync(int id, int? currentUserId)
    {
        var book = await _books.GetDetailsAsync(id);
        if (book is null)
            return null;

        var model = _mapper.Map<BookDetailsViewModel>(book);

        if (currentUserId is > 0)
        {
            model.IsBorrowedByCurrentUser = await _db.Borrows.AnyAsync(b =>
                b.BookId == id && b.UserId == currentUserId && b.ReturnedAt == null);
        }

        var related = await _books.GetRelatedAsync(book.CategoryId, book.Id, 3);
        model.RelatedBooks = _mapper.Map<List<BookListItemViewModel>>(related);

        return model;
    }

    public async Task<BookFormViewModel> GetCreateFormAsync()
    {
        var model = new BookFormViewModel();
        await LoadOptionsAsync(model);
        return model;
    }

    public async Task<BookFormViewModel?> GetEditFormAsync(int id)
    {
        var book = await _db.Books
            .Include(b => b.BookAuthors)
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book is null)
            return null;

        var model = new BookFormViewModel
        {
            Id = book.Id,
            Title = book.Title,
            Isbn = book.Isbn,
            Description = book.Description,
            PublishedYear = book.PublishedYear,
            Pages = book.Pages,
            CategoryId = book.CategoryId,
            PublisherId = book.PublisherId,
            ShelfCode = book.ShelfCode,
            AuthorIds = book.BookAuthors.Select(ba => ba.AuthorId).ToList(),
            IsAvailable = book.IsAvailable,
            ExistingCoverPath = book.CoverImagePath
        };

        await LoadOptionsAsync(model);
        return model;
    }

    public async Task<OperationResult> CreateAsync(BookFormViewModel model)
    {
        if (await IsbnExistsAsync(model.Isbn))
            return OperationResult.Fail("Another book already uses this ISBN.");

        string? coverPath = null;

        if (model.CoverImage is not null)
        {
            if (!ImageStorage.IsSupported(model.CoverImage))
                return OperationResult.Fail("Cover must be a JPG, PNG or WEBP image smaller than 2 MB.");

            coverPath = await ImageStorage.SaveAsync(model.CoverImage, _env.WebRootPath);
        }

        var book = new Book
        {
            Title = model.Title.Trim(),
            Isbn = CleanIsbn(model.Isbn),
            Description = model.Description?.Trim(),
            PublishedYear = model.PublishedYear,
            Pages = model.Pages,
            CategoryId = model.CategoryId,
            PublisherId = model.PublisherId,
            ShelfCode = model.ShelfCode,
            IsAvailable = model.IsAvailable,
            CoverImagePath = coverPath
        };

        await AttachAuthorsAsync(book, model.AuthorIds);

        await _db.Books.AddAsync(book);
        await _db.SaveChangesAsync();

        return OperationResult.Ok($"“{book.Title}” was added to the catalogue.");
    }

    public async Task<OperationResult> UpdateAsync(BookFormViewModel model)
    {
        var book = await _db.Books
            .Include(b => b.BookAuthors)
            .FirstOrDefaultAsync(b => b.Id == model.Id);

        if (book is null)
            return OperationResult.Fail("The book no longer exists.");

        if (await IsbnExistsAsync(model.Isbn, model.Id))
            return OperationResult.Fail("Another book already uses this ISBN.");

        if (model.CoverImage is not null)
        {
            if (!ImageStorage.IsSupported(model.CoverImage))
                return OperationResult.Fail("Cover must be a JPG, PNG or WEBP image smaller than 2 MB.");

            var newPath = await ImageStorage.SaveAsync(model.CoverImage, _env.WebRootPath);
            ImageStorage.Delete(book.CoverImagePath, _env.WebRootPath);
            book.CoverImagePath = newPath;
        }

        book.Title = model.Title.Trim();
        book.Isbn = CleanIsbn(model.Isbn);
        book.Description = model.Description?.Trim();
        book.PublishedYear = model.PublishedYear;
        book.Pages = model.Pages;
        book.CategoryId = model.CategoryId;
        book.PublisherId = model.PublisherId;
        book.ShelfCode = model.ShelfCode;
        book.IsAvailable = model.IsAvailable;

        book.BookAuthors.Clear();
        await AttachAuthorsAsync(book, model.AuthorIds);

        await _db.SaveChangesAsync();

        return OperationResult.Ok($"“{book.Title}” was updated.");
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var book = await _db.Books
            .Include(b => b.Borrows)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book is null)
            return OperationResult.Fail("The book no longer exists.");

        if (book.Borrows.Count > 0)
            return OperationResult.Fail("This book has borrowing history, so it cannot be deleted.");

        _db.Books.Remove(book);
        await _db.SaveChangesAsync();

        ImageStorage.Delete(book.CoverImagePath, _env.WebRootPath);

        return OperationResult.Ok($"“{book.Title}” was removed.");
    }

    public async Task<List<BookListItemViewModel>> GetFeaturedAsync(int count)
    {
        var books = await _books.GetFeaturedAsync(count);
        return _mapper.Map<List<BookListItemViewModel>>(books);
    }

    public async Task<List<BookListItemViewModel>> SearchAsync(string term, int count)
    {
        if (string.IsNullOrWhiteSpace(term))
            return new List<BookListItemViewModel>();

        var books = await _books.SearchTitlesAsync(term.Trim(), Math.Clamp(count, 1, 10));
        return _mapper.Map<List<BookListItemViewModel>>(books);
    }

    /* ----------------------------- helpers ----------------------------- */

    private async Task<bool> IsbnExistsAsync(string? isbn, int exceptId = 0)
    {
        var clean = CleanIsbn(isbn);
        if (clean is null)
            return false;

        return await _db.Books.AnyAsync(b => b.Isbn == clean && b.Id != exceptId);
    }

    private static string? CleanIsbn(string? isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            return null;

        var cleaned = new string(isbn.Where(c => char.IsLetterOrDigit(c)).ToArray()).ToUpperInvariant();
        return cleaned.Length == 0 ? null : cleaned;
    }

    private async Task AttachAuthorsAsync(Book book, IEnumerable<int> authorIds)
    {
        var ids = authorIds.Distinct().ToList();
        if (ids.Count == 0)
            return;

        var authors = await _db.Authors.Where(a => ids.Contains(a.Id)).Select(a => a.Id).ToListAsync();

        foreach (var authorId in authors)
            book.BookAuthors.Add(new BookAuthor { AuthorId = authorId });
    }

    private async Task LoadOptionsAsync(BookFormViewModel model)
    {
        model.CategoryOptions = await _db.Categories
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
            .ToListAsync();

        model.PublisherOptions = await _db.Publishers
            .OrderBy(p => p.Name)
            .Select(p => new SelectListItem(p.Name, p.Id.ToString()))
            .ToListAsync();

        model.ShelfOptions = await _db.Shelves
            .OrderBy(s => s.Code)
            .Select(s => new SelectListItem($"{s.Code} — floor {s.FloorNumber}", s.Code))
            .ToListAsync();

        model.AuthorOptions = await _db.Authors
            .OrderBy(a => a.Name)
            .Select(a => new SelectListItem(a.Name, a.Id.ToString()))
            .ToListAsync();
    }

    private async Task<List<SelectListItem>> CategoryOptionsAsync(int? selected) =>
        await _db.Categories
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem(c.Name, c.Id.ToString()) { Selected = c.Id == selected })
            .ToListAsync();

    private async Task<List<SelectListItem>> AuthorOptionsAsync(int? selected) =>
        await _db.Authors
            .OrderBy(a => a.Name)
            .Select(a => new SelectListItem(a.Name, a.Id.ToString()) { Selected = a.Id == selected })
            .ToListAsync();
}
