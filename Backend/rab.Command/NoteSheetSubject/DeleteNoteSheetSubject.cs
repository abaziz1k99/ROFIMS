using MediatR;
using ViewModels;

namespace Commands.NoteSheetSubject;

/// <summary>Soft-delete (IsDeleted = true) a note-sheet subject.</summary>
public record DeleteNoteSheetSubjectRequest(int Id, string LastUpdatedBy = null)
    : IRequest<ResultViewModel>;
