using MediatR;
using System.Collections.Generic;
using rab.Models;

namespace Queries.NoteSheetInfo
{
    public record GetNoteSheetBackHistory(int NoteSheetId) : IRequest<IEnumerable<NoteSheetBackHistory>>;
}
