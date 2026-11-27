using Library.MVC.Extensions;
using Library.MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library.MVC.Controllers;

public class LoansController : Controller
{
    private readonly ILoanService _loans;

    public LoansController(ILoanService loans) => _loans = loans;

    // GET /Loans — the signed-in member's borrowing history
    public async Task<IActionResult> Index()
    {
        var userId = HttpContext.Session.GetUserId();
        if (userId is null || userId <= 0)
            return RedirectToAction("Login", "Account", new { returnUrl = Url.Action(nameof(Index), "Loans") });

        return View(await _loans.GetForUserAsync(userId.Value));
    }

    // GET /Loans/Admin — every loan in the system (admin only)
    public async Task<IActionResult> Admin()
    {
        if (!HttpContext.Session.IsAdmin())
            return RedirectToAction("Index", "Home");

        return View(await _loans.GetAllAsync());
    }

    // POST /Loans/Borrow/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Borrow(int id)
    {
        var userId = HttpContext.Session.GetUserId();
        if (userId is null || userId <= 0)
            return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Details", "Books", new { id }) });

        var result = await _loans.BorrowAsync(id, userId.Value);
        TempData[result.Success ? "Success" : "Error"] = result.Message;

        return RedirectToAction("Details", "Books", new { id });
    }

    // POST /Loans/Return/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(int id, string? source = null)
    {
        var userId = HttpContext.Session.GetUserId();
        if (userId is null || userId <= 0)
            return RedirectToAction("Login", "Account");

        var result = await _loans.ReturnAsync(id, userId.Value, HttpContext.Session.IsAdmin());
        TempData[result.Success ? "Success" : "Error"] = result.Message;

        return source == "admin"
            ? RedirectToAction(nameof(Admin))
            : RedirectToAction(nameof(Index));
    }
}
