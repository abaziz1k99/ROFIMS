using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Queries.ExBdLeaveClearance;

public record GetApprovedExBdLeaveNoteSheetsForClearanceRequest
    : IRequest<List<ApprovedNoteSheetForPostingOrderDto>>;
