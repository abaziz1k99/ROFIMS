using rab.Models;

namespace Interfaces;

public interface IExBdLeaveApplicationListViewQuery
{
    Task<List<ExBdLeaveApplicationListView>> GetAllAsync(List<int> allowedMemberTypeIds = null, HashSet<int> allowedEmployeeIds = null, bool applyScope = false, CancellationToken cancellationToken = default);
    Task<List<ExBdLeaveApplicationListView>> GetByDateRangeAsync(DateOnly fromDate, DateOnly toDate, List<int> allowedMemberTypeIds = null, HashSet<int> allowedEmployeeIds = null, bool applyScope = false, CancellationToken cancellationToken = default);
    Task<List<ExBdLeaveApplicationListView>> GetByNoteSheetStatusAsync(string noteSheetStatus, List<int> allowedMemberTypeIds = null, HashSet<int> allowedEmployeeIds = null, bool applyScope = false, CancellationToken cancellationToken = default);
}
