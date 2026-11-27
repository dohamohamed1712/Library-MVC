using System.Diagnostics;
using Library.MVC.Data;
using Library.MVC.Extensions;
using Library.MVC.Models;
using Library.MVC.Models.Entities;
using Library.MVC.Models.ViewModels;
using Library.MVC.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.MVC.Controllers;

public class HomeController : Controller
{
    private readonly LibraryDbContext _db;
    private readonly IBookService _books;
    private readonly ILoanService _loans;

    public HomeController(LibraryDbContext db, IBookService books, ILoanService loans)
    {
        _db = db;
        _books = books;
        _loans = loans;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomeViewModel
        {
            TotalBooks = await _db.Books.CountAsync(),
            AvailableBooks = await _db.Books.CountAsync(b => b.IsAvailable),
            TotalAuthors = await _db.Authors.CountAsync(),
            TotalMembers = await _db.Users.CountAsync(u => u.Role == Roles.Member),
            ActiveLoans = await _db.Borrows.CountAsync(b => b.ReturnedAt == null),
            Categories = await _db.Categories
                .Select(c => new CategorySummaryViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    BookCount = c.Books.Count
                })
                .OrderByDescending(c => c.BookCount)
                .Take(6)
                .ToListAsync(),
            FeaturedBooks = await _books.GetFeaturedAsync(6)
        };

        var userId = HttpContext.Session.GetUserId();
        if (userId.HasValue && userId.Value > 0)
            model.MyLoans = await _loans.GetForUserAsync(userId.Value);

        return View(model);
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
