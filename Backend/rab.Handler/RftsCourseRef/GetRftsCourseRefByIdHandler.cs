using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.RftsCourseRef;
using rab.Models;
using ViewModels;

namespace Handler.RftsCourseRef;

public class GetRftsCourseRefByIdHandler
    : IRequestHandler<GetRftsCourseRefByIdRequest, RftsCourseRefDto>
{
    private readonly Entity _db;

    public GetRftsCourseRefByIdHandler(Entity db) => _db = db;

    public async Task<RftsCourseRefDto> Handle(GetRftsCourseRefByIdRequest request, CancellationToken cancellationToken)
    {
        var dto = await _db.RftsCourseRef
            .AsNoTracking()
            .Where(x => x.Id == request.Id && !x.IsDeleted)
            .Select(x => new RftsCourseRefDto
            {
                Id = x.Id,
                CourseRefNo = x.CourseRefNo,
                CourseDate = x.CourseDate,
                Remarks = x.Remarks,
                Status = x.Status
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (dto == null) return null;

        // The by-id read backs both the edit form and the list page's member panel,
        // so it carries the members plus their live RFTS-completion state.
        dto.Members = await _db.RftsCourseRefMember
            .AsNoTracking()
            .Where(m => m.RftsCourseRefId == dto.Id)
            .OrderBy(m => m.Id)
            .Select(m => new RftsCourseRefMemberDto
            {
                Id = m.Id,
                EmployeeId = m.EmployeeId,
                ServiceId = m.ServiceId,
                RabId = m.RabId,
                FullNameEN = m.FullNameEN,
                RankName = m.RankName,
                CorpsName = m.CorpsName,
                TradeName = m.TradeName,
                MotherUnitName = m.MotherUnitName,
                IsRftsCompleted = _db.EmployeeInfo
                    .Any(e => e.EmployeeID == m.EmployeeId && e.IsRFTSComplted == RftsStatus.Yes)
            })
            .ToListAsync(cancellationToken);

        dto.MemberCount = dto.Members.Count;
        return dto;
    }
}
