using rab.Models;
using ViewModels;

namespace Interfaces
{
    public interface IPermanentPostingJoineeDetail : IRepositoryBase<PermanentPostingJoineeDetail>
    {
        Task<List<PermanentPostingJoineeDetailListDto>> GetAllListAsync(List<int> allowedMemberTypeIds = null);
        Task<(List<PermanentPostingJoineeDetailListDto> Items, int TotalCount)> GetPaginatedFilteredAsync(
            PermanentPostingJoineeDetailFilterRequest filter, int pageNo, int rowPerPage, CancellationToken cancellationToken = default);
        Task<int> GetCountFilteredAsync(
            PermanentPostingJoineeDetailFilterRequest filter, CancellationToken cancellationToken = default);
    }
}
