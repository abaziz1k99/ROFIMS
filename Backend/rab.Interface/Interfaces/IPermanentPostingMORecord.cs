using rab.Models;
using ViewModels;

namespace Interfaces
{
    public interface IPermanentPostingMORecord : IRepositoryBase<PermanentPostingMORecord>
    {
        Task<List<PermanentPostingMORecordDto>> GetAllWithEmployeeAsync(List<int> allowedMemberTypeIds = null);
        Task<(List<PermanentPostingMORecordDto> Items, int TotalCount)> GetAllWithEmployeePaginatedAsync(
            Pagination pagination, string search = null, DateOnly? dateFrom = null, DateOnly? dateTo = null);
        Task<int> GetAllWithEmployeeCountAsync(
            string search = null, DateOnly? dateFrom = null, DateOnly? dateTo = null);
        Task<(List<PermanentPostingCombinedReportDto> Items, int TotalCount)> GetCombinedReportPaginatedAsync(
            Pagination pagination, string search = null, DateOnly? dateFrom = null, DateOnly? dateTo = null, bool? entryStatus = null,
            List<int> allowedMemberTypeIds = null, int? rabUnitId = null);
        Task<(List<PostedOutServedReportDto> Items, int TotalCount)> GetPostedOutServedReportPaginatedAsync(
            Pagination pagination, string search = null, DateOnly? dateFrom = null, DateOnly? dateTo = null,
            int? rankId = null, int? presentUnitId = null);
    }
}
