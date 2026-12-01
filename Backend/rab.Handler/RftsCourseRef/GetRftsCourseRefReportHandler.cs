using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.RftsCourseRef;
using rab.Models;
using ViewModels;

namespace Handler.RftsCourseRef;

/// <summary>
/// Builds the nominal-roll export rows. Reads names / ranks / units live from the
/// base tables rather than the member snapshot, because the snapshot stores English
/// only and this report is printed in Bangla.
/// </summary>
public class GetRftsCourseRefReportHandler
    : IRequestHandler<GetRftsCourseRefReportRequest, RftsCourseRefReportDto>
{
    private readonly Entity _db;

    public GetRftsCourseRefReportHandler(Entity db) => _db = db;

    public async Task<RftsCourseRefReportDto> Handle(GetRftsCourseRefReportRequest request, CancellationToken cancellationToken)
    {
        var course = await _db.RftsCourseRef
            .AsNoTracking()
            .Where(x => x.Id == request.Id && !x.IsDeleted)
            .Select(x => new RftsCourseRefReportDto
            {
                Id = x.Id,
                CourseRefNo = x.CourseRefNo,
                CourseDate = x.CourseDate,
                Remarks = x.Remarks
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (course == null) return null;

        var rows =
            from m in _db.RftsCourseRefMember.AsNoTracking()
            where m.RftsCourseRefId == course.Id
            join emp in _db.EmployeeInfo.AsNoTracking() on m.EmployeeId equals emp.EmployeeID into empJoin
            from e in empJoin.DefaultIfEmpty()

                // The employee's own mother unit — the মাতৃ ইউনিট column.
            join unitOrg in _db.MotherOrg.AsNoTracking() on e.LastMotherUnit equals unitOrg.OrgId into unitJoin
            from unit in unitJoin.DefaultIfEmpty()

                // Its parent is the root organisation (Army / Navy / Police / …),
                // which is the band the rows are grouped under. Units sit one level
                // under their root org, so a single hop is enough — the same
                // assumption the posting notesheet SQL makes.
            join rootOrg in _db.MotherOrg.AsNoTracking() on unit.ParentOrg equals rootOrg.OrgId into rootJoin
            from root in rootJoin.DefaultIfEmpty()

            join rankCode in _db.CommonCode.AsNoTracking()
                    .Where(c => c.CodeType == "MotherOrgRank")
                on e.Rank equals rankCode.CodeId into rankJoin
            from rank in rankJoin.DefaultIfEmpty()

            select new RftsCourseRefReportRowDto
            {
                EmployeeId = m.EmployeeId,

                // A unit with no parent IS a root org — fall back to it so rows are
                // never stranded in a nameless band.
                GroupNameEN = (root != null ? root.OrgNameEN : unit.OrgNameEN),
                GroupNameBN = (root != null ? root.OrgNameBN : unit.OrgNameBN),
                GroupSortOrder = (root != null ? root.SortOrder : unit.SortOrder),

                MotherUnitNameEN = unit.OrgNameEN,
                MotherUnitNameBN = unit.OrgNameBN,

                // Snapshot values are the fallback when the employee row has since
                // been cleared, so a printed roll never loses an identifier.
                ServiceId = e.ServiceId ?? m.ServiceId,
                RabId = e.RABID ?? m.RabId,

                RankNameEN = rank.CodeValueEN ?? m.RankName,
                RankNameBN = rank.CodeValueBN,
                RankSortOrder = rank.SortOrder,

                FullNameEN = e.FullNameEN ?? m.FullNameEN,
                FullNameBN = e.FullNameBN
            };

        course.Rows = await rows
            .OrderBy(r => r.GroupSortOrder ?? int.MaxValue)
            .ThenBy(r => r.GroupNameEN)
            .ThenBy(r => r.RankSortOrder ?? int.MaxValue)
            .ThenBy(r => r.FullNameEN)
            .ToListAsync(cancellationToken);

        return course;
    }
}
