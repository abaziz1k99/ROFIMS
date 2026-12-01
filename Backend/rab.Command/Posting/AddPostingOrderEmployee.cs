using MediatR;
using ViewModels;

namespace Commands.Posting;

/// <summary>
/// Add a single employee directly to an existing Posting Order (PostingOrderDetail).
/// Also upserts DraftPostingDetail / DraftInterPostingDetail when TransferRabUnitId is supplied
/// so vw_PostingOrderWithEmployees can resolve the transfer unit.
/// </summary>
public record AddPostingOrderEmployeeRequest(
    int PostingOrderMasterId,
    int EmployeeId,
    int? TransferRabUnitId,
    string AddedBy,
    int? DraftPostingMasterId = null,
    string PostingType = null,
    string Remarks = null
) : IRequest<ResultViewModel>;
