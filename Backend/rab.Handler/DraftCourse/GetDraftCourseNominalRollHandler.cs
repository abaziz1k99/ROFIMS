using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.DraftCourse;
using rab.Models;
using ViewModels;

namespace Handler.DraftCourse;

/// <summary>
/// Builds the nominal-roll rows for a draft course list. Names / ranks / units
/// are read live from the base tables rather than the member snapshot, because
/// the snapshot stores English only and this roll is printed in Bangla.
/// </summary>
public class GetDraftCourseNominalRollHandler
    : IRequestHandler<GetDraftCourseNominalRollRequest, RftsCourseRefReportDto>
{
    private readonly Entity _db;

    public GetDraftCourseNominalRollHandler(Entity db) => _db = db;

    public async Task<RftsCourseRefReportDto> Handle(GetDraftCourseNominalRollRequest request, CancellationToken cancellationToken)
    {
        var draft = await _db.DraftCourseList
            .AsNoTracking()
            .Where(x => x.Id == request.DraftListId)
            .Select(x => new RftsCourseRefReportDto
            {
                Id = x.Id,
                CourseRefNo = x.ListNo,
                CourseDate = x.ListDate
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (draft == null) return null;

        var rows =
            from m in _db.DraftCourseListMember.AsNoTracking()
            where m.DraftCourseListId == draft.Id
            join emp in _db.EmployeeInfo.AsNoTracking() on m.EmployeeId equals emp.EmployeeID into empJoin
            from e in empJoin.DefaultIfEmpty()

                // The employee's own mother unit — the মাতৃ ইউনিট column.
            join unitOrg in _db.MotherOrg.AsNoTracking() on e.LastMotherUnit equals unitOrg.OrgId into unitJoin
            from unit in unitJoin.DefaultIfEmpty()

                // Its parent is the root organisation (Army / Navy / Police / …),
                // which is the band the rows are grouped under. Units sit one level
                // under their root org, so a single hop is enough.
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

        draft.Rows = await rows
            .OrderBy(r => r.GroupSortOrder ?? int.MaxValue)
            .ThenBy(r => r.GroupNameEN)
            .ThenBy(r => r.RankSortOrder ?? int.MaxValue)
            .ThenBy(r => r.FullNameEN)
            .ToListAsync(cancellationToken);

        return draft;
    }
}
