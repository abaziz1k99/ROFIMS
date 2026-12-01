using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ViewModels;

namespace Interfaces;

public interface IExBdLeaveOfficeOrderService
{
    Task<ResultViewModel> CreateOfficeOrderAsync(
        string letterNo,
        string letterDate,
        int noteSheetId,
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
        int? approvalEmployeeId = null);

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
        int? approvalEmployeeId = null);

    Task<List<ExBdLeaveOfficeOrderDto>> GetOfficeOrdersAsync(CancellationToken cancellationToken = default);
    Task<ExBdLeaveOfficeOrderWithDetailsDto> GetOfficeOrderByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ResultViewModel> ApproveOfficeOrderAsync(int id, string approvalNote, string approvedBy, CancellationToken cancellationToken = default);
    Task<ResultViewModel> CancelOfficeOrderAsync(int id, string cancelReason, string cancelledBy, CancellationToken cancellationToken = default);
}
