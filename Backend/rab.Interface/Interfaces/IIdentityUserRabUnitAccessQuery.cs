using System.Collections.Generic;
using System.Threading.Tasks;
using ViewModels;

namespace Interfaces
{
    public interface IIdentityUserRabUnitAccessQuery
    {
        /// <summary>
        /// Returns ONLY the org-node IDs the admin explicitly selected for the user.
        /// May contain IDs at any org-tree level (Unit / Wing / Branch / Sub-Branch /
        /// Section / Sub-Section). Use this for the edit form pre-fill; use
        /// <see cref="GetAccessibleOrgNodeIdsAsync"/> for data-scoping.
        /// </summary>
        Task<List<int>> GetRabUnitIdsByUserIdAsync(string userId);

        /// <summary>
        /// Returns the descendant CLOSURE of a user's selected org-nodes via a
        /// recursive CTE on CommonCode(ParentCodeId). If the admin picked a Wing,
        /// this returns the Wing + its Branches + Sub-Branches + Sections + Sub-
        /// Sections. This is the future-facing semantic — once records carry
        /// deeper-level org IDs (today they only carry Unit-level RABUnitId), data
        /// filters can use this set directly.
        /// </summary>
        Task<List<int>> GetAccessibleOrgNodeIdsAsync(string userId);

        /// <summary>
        /// Resolves the user's selected nodes UP to their containing Unit-level
        /// (root, where <c>ParentCodeId IS NULL</c>) CodeIds. Used by the current
        /// data-scoping queries (employee lists, statistics) because record tables
        /// like <c>EmployeeServiceOverview.RABUnitId</c> only carry Unit-level
        /// hierarchy. Picking a Wing/Branch effectively grants the entire
        /// containing Unit until records are deeper-tagged — that's a deliberate
        /// stepping-stone, not a bug, so the new picker can ship without a
        /// concurrent record-schema migration.
        /// Returns Unit CodeIds the user can scope by; empty list = no rows
        /// selected → callers treat as "unrestricted" (consistent with the
        /// existing flat-Unit picker behaviour).
        /// </summary>
        Task<List<int>> GetScopingUnitIdsAsync(string userId);

        /// <summary>Returns one row per identity user with their assigned RAB Unit IDs and names.</summary>
        Task<List<UserRabUnitAccessDto>> GetAllByUserAsync();
    }
}
