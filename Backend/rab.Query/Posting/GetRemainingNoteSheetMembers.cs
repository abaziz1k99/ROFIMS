using System.Collections.Generic;
using System.Text.Json.Nodes;
using MediatR;

namespace Queries.Posting;

/// <summary>
/// Remaining members (in the draft, not yet on any posting order line for that notesheet)
/// of the given approved New/Inter posting notesheets. Each row has the same shape as
/// GetDraftPostingEmployees / GetDraftInterPostingEmployees plus noteSheetId + noteSheetNo,
/// in notesheet order, then the draft SP's member order.
/// </summary>
public record GetRemainingNoteSheetMembersRequest(List<int> NoteSheetIds, string PostingType)
    : IRequest<List<JsonObject>>;
