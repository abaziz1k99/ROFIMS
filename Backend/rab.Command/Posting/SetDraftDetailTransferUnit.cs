using MediatR;
using ViewModels;

namespace Commands.Posting;

/// <summary>
/// Sets TransferRabUnitId on a DraftPostingDetail (or DraftInterPostingDetail) row
/// identified by DraftPostingMasterId + EmployeeId, without requiring the row's Id.
/// Used when adding a member directly in the Posting Order editor.
/// </summary>
public record SetDraftDetailTransferUnitRequest(
    int DraftPostingMasterId,
    bool IsInterPosting,
    int EmployeeId,
    int? TransferRabUnitId
) : IRequest<ResultViewModel>;
