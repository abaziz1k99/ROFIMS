using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Commands.Posting;

/// <summary>
/// Add one or more employees to an existing Draft Posting master (New or Inter).
/// Employees must have IsSendingNotesheetStatus = 'draft'.
/// </summary>
public record AddDraftPostingDetailRequest(
    int DraftPostingMasterId,
    bool IsInterPosting,
    List<int> EmployeeIds,
    string CreatedBy,
    int? TransferRabUnitId = null,
    string Remarks = null
) : IRequest<ResultViewModel>;
