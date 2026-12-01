using System.Linq;
using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Repositories;

public class ServingMemberFilterOptionsQuery : IServingMemberFilterOptionsQuery
{
    private readonly Entity _db;

    public ServingMemberFilterOptionsQuery(Entity db)
    {
        _db = db;
    }

    public async Task<ServingMemberFilterOptions> GetFilterOptionsAsync(CancellationToken cancellationToken = default)
    {
        // RAB Unit: use "RabUnit" (matches basic-setup rab-unit); DB may also have "RABUNIT" from views
        var types = new[] { "RabUnit", "RABUNIT", "MotherOrgRank", "Corps", "Trade", "District", "AppointmentCategory" };
        var all = await _db.CommonCode
            .AsNoTracking()
            .Where(c => types.Contains(c.CodeType) && c.Status)
            .OrderBy(c => c.CodeType)
            .ThenBy(c => c.SortOrder)
            .ThenBy(c => c.CodeValueEN)
            .Select(c => new { c.CodeType, c.CodeId, c.CodeValueEN, c.OrgId, c.ParentCodeId })
            .ToListAsync(cancellationToken);

        return new ServingMemberFilterOptions
        {
            RabUnits = all.Where(x => x.CodeType == "RabUnit" || x.CodeType == "RABUNIT").Select(x => new ServingMemberFilterOptionsItem { CodeId = x.CodeId, CodeValueEN = x.CodeValueEN ?? "" }).ToList(),
            Ranks = all.Where(x => x.CodeType == "MotherOrgRank").Select(x => new ServingMemberFilterOptionsItem { CodeId = x.CodeId, CodeValueEN = x.CodeValueEN ?? "", OrgId = x.OrgId }).ToList(),
            Corps = all.Where(x => x.CodeType == "Corps").Select(x => new ServingMemberFilterOptionsItem { CodeId = x.CodeId, CodeValueEN = x.CodeValueEN ?? "", OrgId = x.OrgId }).ToList(),
            Trades = all.Where(x => x.CodeType == "Trade").Select(x => new ServingMemberFilterOptionsItem { CodeId = x.CodeId, CodeValueEN = x.CodeValueEN ?? "", OrgId = x.OrgId, ParentCodeId = x.ParentCodeId }).ToList(),
            Districts = all.Where(x => x.CodeType == "District").Select(x => new ServingMemberFilterOptionsItem { CodeId = x.CodeId, CodeValueEN = x.CodeValueEN ?? "" }).ToList(),
            Appointments = all.Where(x => x.CodeType == "AppointmentCategory").Select(x => new ServingMemberFilterOptionsItem { CodeId = x.CodeId, CodeValueEN = x.CodeValueEN ?? "" }).ToList()
        };
    }
}
