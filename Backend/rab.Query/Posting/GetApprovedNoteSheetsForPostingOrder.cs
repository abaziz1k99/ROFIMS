using MediatR;
using ViewModels;

namespace Queries.Posting;

/// <summary>
/// Returns approved NoteSheets of the given type that do NOT yet have
/// a generated Posting Order. Used by the posting-order-generate dropdown.
/// </summary>
public record GetApprovedNoteSheetsForPostingOrderRequest(string NoteSheetType)
    : IRequest<List<ApprovedNoteSheetForPostingOrderDto>>;
