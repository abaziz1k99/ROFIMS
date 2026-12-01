using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Queries.NoteSheetReferenceEmployee
{
    public record GetApprovedNoteSheetsByEmployeeId(int EmployeeId) : IRequest<List<EmployeeApprovedNoteSheetDto>>;
}
