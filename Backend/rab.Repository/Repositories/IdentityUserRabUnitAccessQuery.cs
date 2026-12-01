using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Repositories
{
    public class IdentityUserRabUnitAccessQuery : IIdentityUserRabUnitAccessQuery
    {
        private readonly Entity _db;

        public IdentityUserRabUnitAccessQuery(Entity db)
        {
            _db = db;
        }

        public async Task<List<int>> GetRabUnitIdsByUserIdAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return new List<int>();

            return await _db.IdentityUserRabUnitAccess
                .AsNoTracking()
                .Where(a => a.IdentityUserId == userId)
                .Select(a => a.RabUnitId)
                .ToListAsync();
        }

        /// <summary>
        /// Recursive CTE: starts from the user's selected nodes in
        /// IdentityUserRabUnitAccess and walks DOWN the CommonCode parent chain
        /// to gather every descendant CodeId. RabUnitId column already stores any
        /// CommonCode.CodeId regardless of codeType (RabUnit / RabWing / RabBranch
        /// / RabSubBranch / RabSection / RabSubSection), so no schema change was
        /// needed when the picker became any-depth.
        /// </summary>
        public async Task<List<int>> GetAccessibleOrgNodeIdsAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return new List<int>();

            const string sql = @"
;WITH Roots AS (
    SELECT RabUnitId AS CodeId
    FROM IdentityUserRabUnitAccess
    WHERE IdentityUserId = @userId
),
Closure AS (
    SELECT cc.CodeId
    FROM CommonCode cc
    INNER JOIN Roots r ON cc.CodeId = r.CodeId
    UNION ALL
    SELECT child.CodeId
    FROM CommonCode child
    INNER JOIN Closure c ON child.ParentCodeId = c.CodeId
)
SELECT DISTINCT CodeId AS Value FROM Closure
OPTION (MAXRECURSION 32);";

            var p = new SqlParameter("@userId", userId);
            return await _db.Database
                .SqlQueryRaw<int>(sql, p)
                .ToListAsync();
        }

        /// <summary>
        /// Walks UP from each selected node to its Unit-level ancestor
        /// (parentCodeId IS NULL). The returned set is what current data-scoping
        /// queries should filter against, because record tables only carry
        /// Unit-level RABUnitId today. See the interface XML doc for the broader
        /// reasoning.
        /// </summary>
        public async Task<List<int>> GetScopingUnitIdsAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return new List<int>();

            const string sql = @"
;WITH Selected AS (
    SELECT RabUnitId AS CodeId
    FROM IdentityUserRabUnitAccess
    WHERE IdentityUserId = @userId
),
AncestorChain AS (
    SELECT cc.CodeId, cc.ParentCodeId
    FROM CommonCode cc
    INNER JOIN Selected s ON cc.CodeId = s.CodeId
    UNION ALL
    SELECT parent.CodeId, parent.ParentCodeId
    FROM CommonCode parent
    INNER JOIN AncestorChain ac ON parent.CodeId = ac.ParentCodeId
)
SELECT DISTINCT CodeId AS Value
FROM AncestorChain
WHERE ParentCodeId IS NULL
OPTION (MAXRECURSION 32);";

            var p = new SqlParameter("@userId", userId);
            return await _db.Database
                .SqlQueryRaw<int>(sql, p)
                .ToListAsync();
        }

        public async Task<List<UserRabUnitAccessDto>> GetAllByUserAsync()
        {
            // Pull each access row joined to its node so we can also build a "path"
            // (Unit / Wing / Branch / …) label per entry. Multiple nodes with the
            // same display name at different depths are common — paths disambiguate
            // them in the chip list.
            var rows = await _db.IdentityUserRabUnitAccess
                .AsNoTracking()
                .Join(_db.CommonCode.AsNoTracking(),
                    a => a.RabUnitId,
                    c => c.CodeId,
                    (a, c) => new
                    {
                        a.IdentityUserId,
                        a.RabUnitId,
                        Name = c.CodeValueEN,
                        c.ParentCodeId
                    })
                .ToListAsync();

            // Lookup table for ancestor walk: codeId → (name, codeType, parentId).
            // We pull CodeType too so the segmented form can colour each level
            // (Unit / Wing / Branch / …) in the UI tooltip.
            var allCodes = await _db.CommonCode
                .AsNoTracking()
                .Select(c => new { c.CodeId, c.CodeValueEN, c.CodeType, c.ParentCodeId })
                .ToDictionaryAsync(c => c.CodeId, c => new { c.CodeValueEN, c.CodeType, c.ParentCodeId });

            List<OrgPathSegment> SegmentsOf(int codeId)
            {
                var parts = new List<OrgPathSegment>();
                int? cur = codeId;
                var guard = 0;
                while (cur.HasValue && allCodes.TryGetValue(cur.Value, out var info) && guard++ < 32)
                {
                    if (!string.IsNullOrWhiteSpace(info.CodeValueEN))
                    {
                        parts.Insert(0, new OrgPathSegment
                        {
                            Name = info.CodeValueEN,
                            CodeType = info.CodeType ?? string.Empty
                        });
                    }
                    cur = info.ParentCodeId;
                }
                return parts;
            }

            return rows
                .GroupBy(r => r.IdentityUserId)
                .Select(g =>
                {
                    var segs = g.Select(x => SegmentsOf(x.RabUnitId)).ToList();
                    return new UserRabUnitAccessDto
                    {
                        UserId = g.Key,
                        RabUnitIds = g.Select(x => x.RabUnitId).ToList(),
                        RabUnitNames = g.Select(x => x.Name).Where(n => !string.IsNullOrEmpty(n)).ToList(),
                        // Plain string form, kept for backward compat / accessibility.
                        RabUnitPaths = segs.Select(s => string.Join(" / ", s.Select(p => p.Name)))
                                           .Where(p => !string.IsNullOrEmpty(p))
                                           .ToList(),
                        RabUnitPathSegments = segs
                    };
                })
                .ToList();
        }
    }
}
