using MediatR;
using ViewModels;

namespace Commands.NoteSheetSubject;

public record UpdateNoteSheetSubjectRequest(
    int Id,
    string NoteSheetType,
    string SubjectEN,
    string SubjectBN,
    bool Status,
    string SubjectCategory = null,
    string LastUpdatedBy = null
) : IRequest<ResultViewModel>;
