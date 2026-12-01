using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.NoteSheetSubject;
using rab.Models;
using ViewModels;

namespace Handler.NoteSheetSubject;

public class GetNoteSheetSubjectsPagedHandler
    : IRequestHandler<GetNoteSheetSubjectsPagedRequest, PagedNoteSheetSubjectResult>
{
    private readonly Entity _db;

    public GetNoteSheetSubjectsPagedHandler(Entity db) => _db = db;

    public async Task<PagedNoteSheetSubjectResult> Handle(GetNoteSheetSubjectsPagedRequest request, CancellationToken cancellationToken)
    {
        var query = _db.NoteSheetSubject.AsNoTracking().Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.NoteSheetType))
        {
            var type = request.NoteSheetType.Trim();
            query = query.Where(x => x.NoteSheetType == type);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var s = request.Search.Trim();
            query = query.Where(x => x.SubjectEN.Contains(s) || x.SubjectBN.Contains(s));
        }

        var total = await query.CountAsync(cancellationToken);

        var pageNo = request.PageNo < 1 ? 1 : request.PageNo;
        var pageSize = request.RowPerPage < 1 ? 20 : request.RowPerPage;

        var items = await query
            .OrderBy(x => x.Id)
            .Skip((pageNo - 1) * pageSize)
            .Take(pageSize)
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

        return new PagedNoteSheetSubjectResult { Items = items, Total = total };
    }
}
