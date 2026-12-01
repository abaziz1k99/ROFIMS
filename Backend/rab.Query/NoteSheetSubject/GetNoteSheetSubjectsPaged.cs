using MediatR;
using ViewModels;

namespace Queries.NoteSheetSubject;

/// <summary>
/// Paged list for the basic-setup grid. <paramref name="NoteSheetType"/> empty/null = all types.
/// </summary>
public record GetNoteSheetSubjectsPagedRequest(
    string NoteSheetType,
    string Search,
    int PageNo,
    int RowPerPage
) : IRequest<PagedNoteSheetSubjectResult>;
