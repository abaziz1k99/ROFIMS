using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using rab.Models;
using ViewModels;

namespace Interfaces;

public interface IDraftPostingService
{
    Task<DraftPostingList> AddToDraftNewPostingListAsync(
        List<DraftPostingListMember> members,
        string createdBy,
        CancellationToken cancellationToken = default);

    Task<DraftPostingNoteSheet> CreateDraftNewPostingNoteSheetFromListAsync(
        int draftListId,
        string postingType,
        string createdBy,
        CancellationToken cancellationToken = default);

    Task<List<DraftPostingListDto>> GetDraftNewPostingListsAsync(CancellationToken cancellationToken = default);
    Task<List<DraftPostingNoteSheetDto>> GetDraftNewPostingNoteSheetsAsync(string postingType, string status = null, CancellationToken cancellationToken = default);
    Task<DraftPostingNoteSheetDto> GetDraftPostingNoteSheetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<EmployeePostingFlowStatusDto>> GetEmployeePostingFlowStatusAsync(List<int> employeeIds, string postingType, CancellationToken cancellationToken = default);
    Task<EmployeePostingProcessingStatusDto> GetEmployeePostingProcessingStatusAsync(int employeeId, CancellationToken cancellationToken = default);
}
