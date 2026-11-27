using Library.MVC.Models.Common;
using Library.MVC.Models.Queries;
using Library.MVC.Models.ViewModels;

namespace Library.MVC.Services;

public interface IBookService
{
    Task<BookIndexViewModel> GetIndexAsync(BookQuery query);

    Task<BookDetailsViewModel?> GetDetailsAsync(int id, int? currentUserId);

    Task<BookFormViewModel> GetCreateFormAsync();

    Task<BookFormViewModel?> GetEditFormAsync(int id);

    Task<OperationResult> CreateAsync(BookFormViewModel model);

    Task<OperationResult> UpdateAsync(BookFormViewModel model);

    Task<OperationResult> DeleteAsync(int id);

    Task<List<BookListItemViewModel>> GetFeaturedAsync(int count);

    Task<List<BookListItemViewModel>> SearchAsync(string term, int count);
}
