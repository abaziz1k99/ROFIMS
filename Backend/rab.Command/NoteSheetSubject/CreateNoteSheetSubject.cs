using MediatR;
using ViewModels;

namespace Commands.NoteSheetSubject;

public record CreateNoteSheetSubjectRequest(
    string NoteSheetType,
    string SubjectEN,
    string SubjectBN,
    bool Status,
    string SubjectCategory = null,
    string CreatedBy = null
) : IRequest<ResultViewModel>;
