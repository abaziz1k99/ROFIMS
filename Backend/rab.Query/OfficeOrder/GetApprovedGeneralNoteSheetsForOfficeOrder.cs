using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Queries.OfficeOrder;

public record GetApprovedGeneralNoteSheetsForOfficeOrderRequest
    : IRequest<List<ApprovedNoteSheetForPostingOrderDto>>;
