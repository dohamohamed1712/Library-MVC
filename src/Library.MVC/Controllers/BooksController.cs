using Library.MVC.Extensions;
using Library.MVC.Models.Common;
using Library.MVC.Models.Queries;
using Library.MVC.Models.ViewModels;
using Library.MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library.MVC.Controllers;

public class BooksController : Controller
{
    private readonly IBookService _books;

    public BooksController(IBookService books) => _books = books;

    // GET /Books
    public async Task<IActionResult> Index(BookQuery query)
    {
        return View(await _books.GetIndexAsync(query));
    }

    // GET /Books/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var model = await _books.GetDetailsAsync(id, HttpContext.Session.GetUserId());
        return model is null ? NotFound() : View(model);
    }

    // Lightweight JSON endpoint used by the navbar live search.
    // GET /Books/Search?term=clean
    [HttpGet]
    public async Task<IActionResult> Search(string? term, int count = 6)
    {
        return Json(await _books.SearchAsync(term ?? string.Empty, count));
    }

    // GET /Books/Create
    public async Task<IActionResult> Create()
    {
        return View(await _books.GetCreateFormAsync());
    }

    // POST /Books/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await ReloadOptionsAsync(model);
            return View(model);
        }

        var result = await _books.CreateAsync(model);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message ?? "Could not add the book.");
            await ReloadOptionsAsync(model);
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    // GET /Books/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _books.GetEditFormAsync(id);
        return model is null ? NotFound() : View(model);
    }

    // POST /Books/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BookFormViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        if (!ModelState.IsValid)
        {
            await ReloadOptionsAsync(model);
            return View(model);
        }

        var result = await _books.UpdateAsync(model);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message ?? "Could not update the book.");
            await ReloadOptionsAsync(model);
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Details), new { id });
    }

    // GET /Books/Delete/5 — confirmation screen
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _books.GetDetailsAsync(id, null);
        return model is null ? NotFound() : View(model);
    }

    // POST /Books/DeleteConfirmed/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _books.DeleteAsync(id);
        TempData[result.Success ? "Success" : "Error"] =
            result.Message ?? (result.Success ? "Book removed." : "Could not remove the book.");

        return RedirectToAction(nameof(Index));
    }

    private async Task ReloadOptionsAsync(BookFormViewModel model)
    {
        var fresh = model.Id > 0
            ? await _books.GetEditFormAsync(model.Id)
            : await _books.GetCreateFormAsync();

        if (fresh is null)
            return;

        model.CategoryOptions = fresh.CategoryOptions;
        model.PublisherOptions = fresh.PublisherOptions;
        model.ShelfOptions = fresh.ShelfOptions;
        model.AuthorOptions = fresh.AuthorOptions;
    }
}
