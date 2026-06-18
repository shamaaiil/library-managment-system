using App.Core.Models;

namespace App.Core.Interfaces
{
    public interface IBorrowService
    {
        Task<List<BorrowRecord>> GetAllAsync();
        Task<List<BorrowRecord>> GetActiveAsync();           // Borrowed / Overdue only
        Task<BorrowRecord>       BorrowAsync(string bookId, string memberId, int daysToReturn = 14);
        Task<bool>               ReturnAsync(string borrowId);
        Task<List<BorrowRecord>> SearchAsync(string text);
    }
}
