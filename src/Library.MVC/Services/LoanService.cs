using AutoMapper;
using Library.MVC.Data;
using Library.MVC.Models.Common;
using Library.MVC.Models.Entities;
using Library.MVC.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Library.MVC.Services;

public class LoanService : ILoanService
{
    private const int LoanDays = 14;
    private const decimal DailyFine = 1m;

    private readonly LibraryDbContext _db;
    private readonly IMapper _mapper;

    public LoanService(LibraryDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<List<BorrowListItemViewModel>> GetForUserAsync(int userId)
    {
        var loans = await Query()
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.ReturnedAt == null)
            .ThenByDescending(b => b.BorrowedAt)
            .ToListAsync();

        return _mapper.Map<List<BorrowListItemViewModel>>(loans);
    }

    public async Task<List<BorrowListItemViewModel>> GetAllAsync()
    {
        var loans = await Query()
            .OrderByDescending(b => b.ReturnedAt == null)
            .ThenByDescending(b => b.BorrowedAt)
            .ToListAsync();

        return _mapper.Map<List<BorrowListItemViewModel>>(loans);
    }

    public async Task<OperationResult> BorrowAsync(int bookId, int userId)
    {
        var book = await _db.Books.FindAsync(bookId);
        if (book is null)
            return OperationResult.Fail("That book is no longer in the catalogue.");

        if (!book.IsAvailable)
            return OperationResult.Fail("This copy is currently on loan.");

        if (await _db.Borrows.AnyAsync(b => b.BookId == bookId && b.ReturnedAt == null))
            return OperationResult.Fail("This copy already has an active loan.");

        if (!await _db.Users.AnyAsync(u => u.Id == userId))
            return OperationResult.Fail("Please sign in before borrowing a book.");

        var today = DateTime.UtcNow;
        _db.Borrows.Add(new Borrow
        {
            BookId = bookId,
            UserId = userId,
            BorrowedAt = today,
            DueDate = today.AddDays(LoanDays)
        });

        book.IsAvailable = false;
        await _db.SaveChangesAsync();

        return OperationResult.Ok($"“{book.Title}” is yours — due back in {LoanDays} days.");
    }

    public async Task<OperationResult> ReturnAsync(int borrowId, int userId, bool isAdmin)
    {
        var borrow = await _db.Borrows
            .Include(b => b.Book)
            .FirstOrDefaultAsync(b => b.Id == borrowId);

        if (borrow is null)
            return OperationResult.Fail("That loan could not be found.");

        if (borrow.ReturnedAt is not null)
            return OperationResult.Fail("This book has already been returned.");

        if (!isAdmin && borrow.UserId != userId)
            return OperationResult.Fail("You can only return books you borrowed.");

        var lateDays = Math.Max(0, (DateTime.UtcNow.Date - borrow.DueDate.Date).Days);
        borrow.ReturnedAt = DateTime.UtcNow;
        borrow.Fee = lateDays * DailyFine;

        if (borrow.Book is not null)
            borrow.Book.IsAvailable = true;

        await _db.SaveChangesAsync();

        var message = lateDays > 0
            ? $"Returned {lateDays} day(s) late — a fine of {borrow.Fee:0.00} EGP was recorded."
            : "Returned on time. Thank you!";

        return OperationResult.Ok(message);
    }

    private IQueryable<Borrow> Query() =>
        _db.Borrows
            .AsNoTracking()
            .Include(b => b.Book)
            .Include(b => b.User)
            .AsSplitQuery();
}
