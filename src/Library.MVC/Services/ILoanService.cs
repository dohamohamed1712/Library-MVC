using Library.MVC.Models.Common;
using Library.MVC.Models.ViewModels;

namespace Library.MVC.Services;

public interface ILoanService
{
    Task<List<BorrowListItemViewModel>> GetForUserAsync(int userId);

    Task<List<BorrowListItemViewModel>> GetAllAsync();

    Task<OperationResult> BorrowAsync(int bookId, int userId);

    Task<OperationResult> ReturnAsync(int borrowId, int userId, bool isAdmin);
}
