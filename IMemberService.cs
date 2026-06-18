using App.Core.Models;

namespace App.Core.Interfaces
{
    // IBookService — defines the contract for all book data operations.
    // The UI depends ONLY on this interface, never on the concrete service class.
    // This mirrors the IProductService pattern from the lectures.
    public interface IBookService
    {
        Task<List<Book>>   GetAllAsync();
        Task<Book?>        GetByIdAsync(string id);
        Task<Book>         AddAsync(Book book);
        Task<bool>         UpdateAsync(Book book);
        Task<bool>         DeleteAsync(string id);
        Task<List<Book>>   SearchAsync(string text, BookGenre? genre = null);
    }
}
