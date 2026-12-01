using MediatR;
using ViewModels;

namespace Commands.Posting;

/// <summary>
/// Delete an empty Draft Inter Posting list (no members, and no note-sheet generated).
/// </summary>
public record DeleteDraftInterPostingRequest(int Id) : IRequest<ResultViewModel>;