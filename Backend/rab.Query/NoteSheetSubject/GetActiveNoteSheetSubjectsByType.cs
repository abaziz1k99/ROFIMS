using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Queries.NoteSheetSubject;

/// <summary>Active-only subjects for a given note-sheet type (consumer dropdowns).</summary>
public record GetActiveNoteSheetSubjectsByTypeRequest(string NoteSheetType)
    : IRequest<List<NoteSheetSubjectDto>>;
