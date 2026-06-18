using App.Core.Models;

namespace App.Core.Interfaces
{
    public interface IMemberService
    {
        Task<List<Member>>  GetAllAsync();
        Task<Member?>       GetByIdAsync(string id);
        Task<Member>        AddAsync(Member member);
        Task<bool>          UpdateAsync(Member member);
        Task<bool>          DeleteAsync(string id);
        Task<List<Member>>  SearchAsync(string text, MemberType? type = null);
    }
}
