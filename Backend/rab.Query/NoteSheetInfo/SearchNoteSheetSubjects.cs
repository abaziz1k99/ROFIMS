using MediatR;

namespace Queries.NoteSheetInfo
{
    public record SearchNoteSheetSubjects(string Query) : IRequest<IEnumerable<string>>;
}
