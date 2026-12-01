using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.RftsCourseRef;
using rab.Models;
using ViewModels;

namespace Handler.RftsCourseRef;

public class GetActiveRftsCourseRefsHandler
    : IRequestHandler<GetActiveRftsCourseRefsRequest, List<RftsCourseRefDto>>
{
    private readonly Entity _db;

    public GetActiveRftsCourseRefsHandler(Entity db) => _db = db;

    public async Task<List<RftsCourseRefDto>> Handle(GetActiveRftsCourseRefsRequest request, CancellationToken cancellationToken)
    {
        return await _db.RftsCourseRef
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.Status)
            .OrderByDescending(x => x.CourseDate)
            .ThenByDescending(x => x.Id)
            .Select(x => new RftsCourseRefDto
            {
                Id = x.Id,
                CourseRefNo = x.CourseRefNo,
                CourseDate = x.CourseDate,
                Remarks = x.Remarks,
                Status = x.Status,
                MemberCount = _db.RftsCourseRefMember.Count(m => m.RftsCourseRefId == x.Id)
            })
            .ToListAsync(cancellationToken);
    }
}
