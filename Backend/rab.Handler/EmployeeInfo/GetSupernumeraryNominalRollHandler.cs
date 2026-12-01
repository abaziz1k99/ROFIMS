using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.EmployeeInfo;
using rab.Models;
using ViewModels;

namespace Handler.EmployeeInfo;

/// <summary>
/// Builds the rows for the supernumerary RAB-ID allocation roll. Everything is
/// read live from the base tables because the roll is printed in Bangla and no
/// list view carries the Bangla district / unit names.
/// </summary>
public class GetSupernumeraryNominalRollHandler
    : IRequestHandler<GetSupernumeraryNominalRollRequest, SupernumeraryRollDto>
{
    private readonly Entity _db;

    public GetSupernumeraryNominalRollHandler(Entity db) => _db = db;

    // The member's own permanent address, and the spouse's. 'WifePermanent' is a
    // legacy spelling of 'SpousePermanent' still present in older rows.
    private const string Permanent = "Permanent";
    private static readonly string[] SpouseTypes = { "SpousePermanent", "WifePermanent" };

    public async Task<SupernumeraryRollDto> Handle(GetSupernumeraryNominalRollRequest request, CancellationToken cancellationToken)
    {
        var result = new SupernumeraryRollDto();

        var ids = (request.EmployeeIds ?? new List<int>()).Distinct().ToList();
        if (ids.Count == 0) return result;

        // ── Districts, resolved per employee ─────────────────────────────
        // Newest active address per location type wins, matching the posting
        // notesheet SQL (ORDER BY AddressId DESC).
        var addresses = await _db.AddressInfo
            .AsNoTracking()
            .Where(a => ids.Contains(a.EmployeeID) && a.Active && a.DistrictType != null
                     && (a.LocationType == Permanent || SpouseTypes.Contains(a.LocationType)))
            .Select(a => new { a.EmployeeID, a.AddressId, a.LocationType, a.DistrictType })
            .ToListAsync(cancellationToken);

        var ownDistrictId = addresses
            .Where(a => a.LocationType == Permanent)
            .GroupBy(a => a.EmployeeID)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(a => a.AddressId).First().DistrictType);

        var spouseDistrictId = addresses
            .Where(a => SpouseTypes.Contains(a.LocationType))
            .GroupBy(a => a.EmployeeID)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(a => a.AddressId).First().DistrictType);

        // ── Employee core + unit + root org + rank ───────────────────────
        var core = await (
            from e in _db.EmployeeInfo.AsNoTracking()
            where ids.Contains(e.EmployeeID)

            join unitOrg in _db.MotherOrg.AsNoTracking() on e.LastMotherUnit equals unitOrg.OrgId into unitJoin
            from unit in unitJoin.DefaultIfEmpty()

                // Units sit one level under their root org (Army / Navy / Police / …),
                // which is the band the rows are grouped under.
            join rootOrg in _db.MotherOrg.AsNoTracking() on unit.ParentOrg equals rootOrg.OrgId into rootJoin
            from root in rootJoin.DefaultIfEmpty()

            join rankCode in _db.CommonCode.AsNoTracking().Where(c => c.CodeType == "MotherOrgRank")
                on e.Rank equals rankCode.CodeId into rankJoin
            from rank in rankJoin.DefaultIfEmpty()

            select new
            {
                e.EmployeeID,
                e.ServiceId,
                e.RABID,
                e.FullNameEN,
                e.FullNameBN,
                e.JoiningDate,
                // The unit's own district falls back to the organisation's, the
                // same precedence the posting notesheet lookup uses.
                MotherUnitDistrictId = e.LastMotherUnitDistrictId ?? (unit != null ? unit.DistrictId : null),
                UnitNameEN = unit != null ? unit.OrgNameEN : null,
                UnitNameBN = unit != null ? unit.OrgNameBN : null,
                GroupNameEN = root != null ? root.OrgNameEN : (unit != null ? unit.OrgNameEN : null),
                GroupNameBN = root != null ? root.OrgNameBN : (unit != null ? unit.OrgNameBN : null),
                GroupSortOrder = root != null ? root.SortOrder : (unit != null ? unit.SortOrder : null),
                RankNameEN = rank != null ? rank.CodeValueEN : null,
                RankNameBN = rank != null ? rank.CodeValueBN : null,
                RankSortOrder = rank != null ? rank.SortOrder : (int?)null
            }).ToListAsync(cancellationToken);

        // ── District names, looked up once for every id in play ──────────
        var districtIds = ownDistrictId.Values
            .Concat(spouseDistrictId.Values)
            .Concat(core.Select(c => c.MotherUnitDistrictId))
            .Where(d => d != null)
            .Select(d => d.Value)
            .Distinct()
            .ToList();

        var districts = await _db.CommonCode
            .AsNoTracking()
            .Where(c => c.CodeType == "District" && districtIds.Contains(c.CodeId))
            .Select(c => new { c.CodeId, c.CodeValueEN, c.CodeValueBN })
            .ToListAsync(cancellationToken);

        var districtEN = districts.ToDictionary(d => d.CodeId, d => d.CodeValueEN);
        var districtBN = districts.ToDictionary(d => d.CodeId, d => d.CodeValueBN);

        static string Lookup(Dictionary<int, string> map, int? id)
            => id != null && map.TryGetValue(id.Value, out var v) ? v : null;

        result.Rows = core
            .Select(c =>
            {
                ownDistrictId.TryGetValue(c.EmployeeID, out var ownId);
                spouseDistrictId.TryGetValue(c.EmployeeID, out var spId);

                return new SupernumeraryRollRowDto
                {
                    EmployeeId = c.EmployeeID,
                    GroupNameEN = c.GroupNameEN,
                    GroupNameBN = c.GroupNameBN,
                    GroupSortOrder = c.GroupSortOrder,
                    ServiceId = c.ServiceId,
                    RankNameEN = c.RankNameEN,
                    RankNameBN = c.RankNameBN,
                    RankSortOrder = c.RankSortOrder,
                    FullNameEN = c.FullNameEN,
                    FullNameBN = c.FullNameBN,
                    OwnDistrictEN = Lookup(districtEN, ownId),
                    OwnDistrictBN = Lookup(districtBN, ownId),
                    SpouseDistrictEN = Lookup(districtEN, spId),
                    SpouseDistrictBN = Lookup(districtBN, spId),
                    MotherUnitNameEN = c.UnitNameEN,
                    MotherUnitNameBN = c.UnitNameBN,
                    MotherUnitDistrictEN = Lookup(districtEN, c.MotherUnitDistrictId),
                    MotherUnitDistrictBN = Lookup(districtBN, c.MotherUnitDistrictId),
                    JoiningDate = c.JoiningDate,
                    RabId = c.RABID
                };
            })
            .OrderBy(r => r.GroupSortOrder ?? int.MaxValue)
            .ThenBy(r => r.GroupNameEN)
            .ThenBy(r => r.RankSortOrder ?? int.MaxValue)
            .ThenBy(r => r.FullNameEN)
            .ToList();

        return result;
    }
}
