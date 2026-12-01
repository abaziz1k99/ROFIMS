using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.NoteSheetSubject;
using rab.Models;
using ViewModels;

namespace Handler.NoteSheetSubject;

public class GetActiveNoteSheetSubjectsByTypeHandler
    : IRequestHandler<GetActiveNoteSheetSubjectsByTypeRequest, List<NoteSheetSubjectDto>>
{
    private readonly Entity _db;

    public GetActiveNoteSheetSubjectsByTypeHandler(Entity db) => _db = db;

    public async Task<List<NoteSheetSubjectDto>> Handle(GetActiveNoteSheetSubjectsByTypeRequest request, CancellationToken cancellationToken)
    {
        var type = (request.NoteSheetType ?? string.Empty).Trim();

        return await _db.NoteSheetSubject.AsNoTracking()
            .Where(x => !x.IsDeleted && x.Status && x.NoteSheetType == type)
            .OrderBy(x => x.Id)
            .Select(x => new NoteSheetSubjectDto
            {
                Id = x.Id,
                NoteSheetType = x.NoteSheetType,
                SubjectEN = x.SubjectEN,
                SubjectBN = x.SubjectBN,
                Status = x.Status,
                SubjectCategory = x.SubjectCategory
            })
            .ToListAsync(cancellationToken);
    }
}
