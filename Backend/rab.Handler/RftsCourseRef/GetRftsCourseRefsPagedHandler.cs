using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.RftsCourseRef;
using rab.Models;
using ViewModels;

namespace Handler.RftsCourseRef;

public class GetRftsCourseRefsPagedHandler
    : IRequestHandler<GetRftsCourseRefsPagedRequest, PagedRftsCourseRefResult>
{
    private readonly Entity _db;

    public GetRftsCourseRefsPagedHandler(Entity db) => _db = db;

    public async Task<PagedRftsCourseRefResult> Handle(GetRftsCourseRefsPagedRequest request, CancellationToken cancellationToken)
    {
        var query = _db.RftsCourseRef.AsNoTracking().Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var s = request.Search.Trim();
            query = query.Where(x => x.CourseRefNo.Contains(s) || (x.Remarks != null && x.Remarks.Contains(s)));
        }

        var total = await query.CountAsync(cancellationToken);

        var pageNo = request.PageNo < 1 ? 1 : request.PageNo;
        var pageSize = request.RowPerPage < 1 ? 20 : request.RowPerPage;

        var items = await query
            // Newest course first — the grid is used to find a recently added course.
            .OrderByDescending(x => x.CourseDate)
            .ThenByDescending(x => x.Id)
            .Skip((pageNo - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new RftsCourseRefDto
            {
                Id = x.Id,
                CourseRefNo = x.CourseRefNo,
                CourseDate = x.CourseDate,
                Remarks = x.Remarks,
                Status = x.Status,
                // Count only — the grid never renders the member rows themselves.
                MemberCount = _db.RftsCourseRefMember.Count(m => m.RftsCourseRefId == x.Id)
            })
            .ToListAsync(cancellationToken);

        return new PagedRftsCourseRefResult { Items = items, Total = total };
    }
}
