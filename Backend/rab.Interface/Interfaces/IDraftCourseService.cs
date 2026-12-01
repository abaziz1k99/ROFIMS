using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using rab.Models;
using ViewModels;

namespace Interfaces;

public interface IDraftCourseService
{
    Task<DraftCourseList> AddToDraftCourseListAsync(
        string courseNo,
        List<DraftCourseListMember> members,
        int? courseNameId,
        string createdBy,
        DateOnly? dateFrom = null,
        DateOnly? dateTo = null,
        CancellationToken cancellationToken = default);

    Task RemoveMembersFromDraftAsync(int draftListId, IEnumerable<int> employeeIds, CancellationToken cancellationToken = default);

    Task AddMembersToDraftAsync(int draftListId, List<DraftCourseListMember> members, CancellationToken cancellationToken = default);

    Task<List<DraftCourseListDto>> GetDraftCourseListsAsync(CancellationToken cancellationToken = default);

    /// <summary>Lists that have passed first approval and await final approval.</summary>
    Task<List<DraftCourseListDto>> GetPendingApprovalListsAsync(CancellationToken cancellationToken = default);

    /// <summary>First approval: moves a Draft list to PendingFinalApproval (does not complete it).</summary>
    Task MoveDraftToPendingAsync(int draftListId, string updatedBy, CancellationToken cancellationToken = default);

    Task<DraftCourseListDto> GetDraftCourseListByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<int> SendFromDraftToCourseAsync(int draftListId, string createdBy, string courseNo = null, int? courseType = null, int? courseName = null, int? trainingInstituteId = null, DateOnly? dateFrom = null, DateOnly? dateTo = null, string result = null, string auth = null, string remarks = null, Dictionary<int, string> memberRemarks = null, CancellationToken cancellationToken = default);

    Task DeleteDraftAsync(int draftListId, CancellationToken cancellationToken = default);

    Task<List<RftsTrainingDto>> GetAllRftsTrainingAsync(CancellationToken cancellationToken = default);

    Task<List<RftsTrainingDto>> GetRftsTrainingByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Course-group headers (one row per CourseNo, with member count) for the
    /// /emp-rfts-completed list. No employee join — members are loaded lazily.
    /// </summary>
    Task<List<RftsCourseSummaryDto>> GetRftsCourseSummariesAsync(CancellationToken cancellationToken = default);

    /// <summary>Members of a single RFTS course group, resolved by CourseNo.</summary>
    Task<List<RftsTrainingDto>> GetRftsTrainingByCourseNoAsync(string courseNo, CancellationToken cancellationToken = default);
}
