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
/// Builds the nominal-roll rows for one completed RFTS course. Names / ranks /
/// units are read live from the base tables rather than the training row,
/// because those carry English only and this roll is printed in Bangla.
/// </summary>
public class GetRftsTrainingNominalRollHandler
    : IRequestHandler<GetRftsTrainingNominalRollRequest, RftsCourseRefReportDto>
{
    private readonly Entity _db;

    public GetRftsTrainingNominalRollHandler(Entity db) => _db = db;

    public async Task<RftsCourseRefReportDto> Handle(GetRftsTrainingNominalRollRequest request, CancellationToken cancellationToken)
    {
        var courseNo = (request.CourseNo ?? string.Empty).Trim();

        var training = _db.RftsTraining.AsNoTracking();

        // The page groups by CourseNo, and rows with no course number collapse
        // into a single "no course" group — match that here.
        training = string.IsNullOrWhiteSpace(courseNo)
            ? training.Where(t => t.CourseNo == null || t.CourseNo == "")
            : training.Where(t => t.CourseNo == courseNo);

        // The course header has no table of its own; take the date off the rows.
        var header = await training
            .OrderBy(t => t.Id)
            .Select(t => new { t.DateFrom })
            .FirstOrDefaultAsync(cancellationToken);

        if (header == null) return null;

        var dto = new RftsCourseRefReportDto
        {
            Id = 0,
            CourseRefNo = courseNo,
            CourseDate = header.DateFrom ?? default
        };

        var rows =
            from t in training
            join emp in _db.EmployeeInfo.AsNoTracking() on t.EmployeeId equals emp.EmployeeID into empJoin
            from e in empJoin.DefaultIfEmpty()

                // The employee's own mother unit — the মাতৃ ইউনিট column.
            join unitOrg in _db.MotherOrg.AsNoTracking() on e.LastMotherUnit equals unitOrg.OrgId into unitJoin
            from unit in unitJoin.DefaultIfEmpty()

                // Its parent is the root organisation (Army / Navy / Police / …),
                // which is the band the rows are grouped under.
            join rootOrg in _db.MotherOrg.AsNoTracking() on unit.ParentOrg equals rootOrg.OrgId into rootJoin
            from root in rootJoin.DefaultIfEmpty()

            join rankCode in _db.CommonCode.AsNoTracking()
                    .Where(c => c.CodeType == "MotherOrgRank")
                on e.Rank equals rankCode.CodeId into rankJoin
            from rank in rankJoin.DefaultIfEmpty()

            select new RftsCourseRefReportRowDto
            {
                EmployeeId = t.EmployeeId,

                // A unit with no parent IS a root org — fall back to it so rows are
                // never stranded in a nameless band.
                GroupNameEN = (root != null ? root.OrgNameEN : unit.OrgNameEN),
                GroupNameBN = (root != null ? root.OrgNameBN : unit.OrgNameBN),
                GroupSortOrder = (root != null ? root.SortOrder : unit.SortOrder),

                MotherUnitNameEN = unit.OrgNameEN,
                MotherUnitNameBN = unit.OrgNameBN,

                ServiceId = e.ServiceId,
                RabId = e.RABID,

                RankNameEN = rank.CodeValueEN,
                RankNameBN = rank.CodeValueBN,
                RankSortOrder = rank.SortOrder,

                FullNameEN = e.FullNameEN,
                FullNameBN = e.FullNameBN
            };

        dto.Rows = await rows
            .OrderBy(r => r.GroupSortOrder ?? int.MaxValue)
            .ThenBy(r => r.GroupNameEN)
            .ThenBy(r => r.RankSortOrder ?? int.MaxValue)
            .ThenBy(r => r.FullNameEN)
            .ToListAsync(cancellationToken);

        return dto;
    }
}
