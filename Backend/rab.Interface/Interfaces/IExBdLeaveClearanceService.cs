using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ViewModels;

namespace Interfaces;

public interface IExBdLeaveClearanceService
{
    Task<ResultViewModel> CreateClearanceAsync(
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

    Task<ResultViewModel> UpdateClearanceAsync(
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

    Task<List<ExBdLeaveClearanceDto>> GetClearancesAsync(CancellationToken cancellationToken = default);
    Task<ExBdLeaveClearanceWithDetailsDto> GetClearanceByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ResultViewModel> ApproveClearanceAsync(int id, string approvalNote, string approvedBy, CancellationToken cancellationToken = default);
    Task<ResultViewModel> CancelClearanceAsync(int id, string cancelReason, string cancelledBy, CancellationToken cancellationToken = default);
}
