using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Commands.Posting;

/// <summary>Remove employees from a draft posting list (New or Inter) and revert their status back to supernumerary.
/// Optionally accepts notesheet context so removal history can be logged.</summary>
public record RemoveDraftPostingDetailsRequest(
    int DraftPostingMasterId,
    List<int> DetailIds,
    bool IsInterPosting,
    int? NoteSheetId = null,
    string NoteSheetNo = null,
    string RemovedFromStep = null
) : IRequest<ResultViewModel>;
