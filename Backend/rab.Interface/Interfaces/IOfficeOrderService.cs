using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ViewModels;

namespace Interfaces;

public interface IOfficeOrderService
{
    Task<ResultViewModel> CreateOfficeOrderAsync(
        string letterNo,
        string letterDate,
        int? noteSheetId,
        string subject,
        string addressTo,
        string referenceNo,
        string body,
        string onulipi,
        string attachments,
        string textType,
        string filesReferences,
        string remarks,
        string createdBy,
        CancellationToken cancellationToken = default,
        int? postingOrderNumberConfigId = null,
        int? approvalEmployeeId = null,
        OfficeOrderOwnFields ownFields = null);

    Task<ResultViewModel> UpdateOfficeOrderAsync(
        int id,
        string letterNo,
        string letterDate,
        string subject,
        string addressTo,
        string referenceNo,
        string body,
        string onulipi,
        string attachments,
        string textType,
        string filesReferences,
        string status,
        string remarks,
        string updatedBy,
        CancellationToken cancellationToken = default,
        int? approvalEmployeeId = null,
        OfficeOrderOwnFields ownFields = null);

    Task<List<GeneralNotesheetOfficeOrderDto>> GetGeneralNotesheetOfficeOrdersAsync(CancellationToken cancellationToken = default);
    Task<GeneralNotesheetOfficeOrderWithDetailsDto> GetOfficeOrderByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<OfficeOrderMemberDto>> GetOfficeOrderMembersAsync(int officeOrderId, CancellationToken cancellationToken = default);
    /// <summary>The given orders expanded to one row per member — filtered and paged in SQL.</summary>
    Task<OfficeOrderMemberRowsPage> GetOfficeOrderMemberRowsPagedAsync(List<int> orderIds, OfficeOrderMemberRowFilter filter,
        int pageNo, int pageSize, bool includeOptions, CancellationToken cancellationToken = default);

    Task<ResultViewModel> ApproveOfficeOrderAsync(int id, string approvalNote, string approvedBy, CancellationToken cancellationToken = default);
    /// <summary>Show or hide the members table in the order (blocked once approved).</summary>
    Task<ResultViewModel> SetShowMembersTableAsync(int id, bool showMembersTable, string updatedBy, CancellationToken cancellationToken = default);
    Task<ResultViewModel> CancelOfficeOrderAsync(int id, string cancelReason, string cancelledBy, CancellationToken cancellationToken = default);
}
