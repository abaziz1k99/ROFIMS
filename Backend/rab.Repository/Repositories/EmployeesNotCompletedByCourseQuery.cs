using System;
using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Repositories;

public class EmployeesNotCompletedByCourseQuery : IEmployeesNotCompletedByCourseQuery
{
    private readonly Entity _db;

    public EmployeesNotCompletedByCourseQuery(Entity db) => _db = db;

    /// <summary>
    /// Server-side autocomplete for "Select Employee RFTS" on /emp-send-to-course.
    /// Returns up to <c>filter.Take</c> (default 50, max 200) employees whose
    /// FullNameEN / ServiceId / RABID contains <c>filter.Query</c> (case-insensitive
    /// substring). With ~50k employees in production, an unfiltered call would
    /// crash the dropdown — when <c>Query</c> is null/whitespace the method
    /// returns an empty list on purpose, so the FE only fetches once the user
    /// has typed at least one character.
    ///
    /// Always excludes employees whose <c>PostingStatus == "ExMember"</c>.
    /// Further restricted by <paramref name="allowedMemberTypeIds"/> when set
    /// (caller's member-type access scope).
    ///
    /// <paramref name="courseNameId"/> is preserved on the signature for
    /// binary compatibility but no longer affects filtering.
    /// </summary>
    public async Task<List<EmployeeSearchInfo>> GetEmployeesNotCompletedByCourseNameAsync(
        int courseNameId,
        EmployeeCourseFilterRequest filter = null,
        List<int>? allowedMemberTypeIds = null,
        CancellationToken cancellationToken = default)
    {
        var rawQuery = (filter?.Query ?? string.Empty).Trim();
        if (rawQuery.Length == 0)
            return new List<EmployeeSearchInfo>();

        var take = filter?.Take ?? 50;
        if (take <= 0) take = 50;
        if (take > 200) take = 200;

        // Exclude ex-members via the underlying EmployeeInfo.PostingStatus.
        // The view doesn't carry PostingStatus, so we resolve ex-member IDs
        // once per request and subtract them from the result.
        var exMemberIds = await _db.EmployeeInfo
            .AsNoTracking()
            .Where(e => e.PostingStatus == "ExMember")
            .Select(e => e.EmployeeID)
            .ToListAsync(cancellationToken);

        var like = "%" + rawQuery + "%";
        var query = _db.VwEmployeeSearchInfo
            .AsNoTracking()
            .Where(e => !exMemberIds.Contains(e.EmployeeID))
            .Where(e =>
                (e.FullNameEN != null && EF.Functions.Like(e.FullNameEN, like))
             || (e.ServiceId  != null && EF.Functions.Like(e.ServiceId,  like))
             || (e.RABID      != null && EF.Functions.Like(e.RABID,      like)));

        // Access-scope (member-type only — no org-tree on this endpoint).
        if (allowedMemberTypeIds is { Count: > 0 })
        {
            var mtIds = allowedMemberTypeIds;
            query = query.Where(e => e.MemberTypeId != null && mtIds.Contains(e.MemberTypeId.Value));
        }

        // Materialise a slightly larger window so post-dedup we still have
        // enough rows to fill the requested page. The view *should* be 1:1
        // with EmployeeInfo, but historically rows have been observed
        // repeating (some CommonCode joins resolved to multiple rows). Take
        // 2x then collapse client-side; cap at the final `take`.
        var rows = await query
            .OrderBy(e => e.FullNameEN)
            .Take(take * 2)
            .ToListAsync(cancellationToken);
        var seen = new HashSet<int>();
        var deduped = new List<EmployeeSearchInfo>(take);
        foreach (var row in rows)
        {
            if (deduped.Count >= take) break;
            if (seen.Add(row.EmployeeID)) deduped.Add(row);
        }
        return deduped;
    }

    /// <inheritdoc />
    public async Task<List<EmployeeSearchInfo>> GetEmployeesPendingRftsAsync(
        EmployeeCourseFilterRequest filter = null,
        List<int>? allowedMemberTypeIds = null,
        CancellationToken cancellationToken = default)
    {
        // IDs of employees still pending RFTS (column NULL or No) — resolved from
        // the base table because the search view doesn't carry IsRFTSComplted. The
        // "Mother Organization" filter is also applied here: it targets
        // EmployeeInfo.OrgId (what the getAllActiveMotherOrgs dropdown returns), which
        // the search view doesn't expose — the view's LastMotherUnitId is the Mother
        // *Unit*, a different dimension. Ex-members are subtracted out too (the view
        // has no PostingStatus either).
        // Employees already sitting in a draft course list — excluded so the picker
        // never offers someone who's already been added to a (not-yet-approved) draft.
        var draftEmployeeIds = await _db.DraftCourseListMember
            .AsNoTracking()
            .Select(m => m.EmployeeId)
            .Distinct()
            .ToListAsync(cancellationToken);
        var draftSet = draftEmployeeIds.ToHashSet();

        // Entry gate for /emp-send-to-course: only employees already selected onto
        // an RFTS Course / Reference are candidates. Deleting a course removes its
        // member rows, so everything in this table belongs to a live course — no
        // IsDeleted join is needed. Null when the caller didn't ask for the gate
        // (/emp-rfts-course-ref builds that selection, so it must see everyone).
        HashSet<int>? courseRefSet = null;
        if (filter?.OnlyCourseRefMembers == true)
        {
            var courseRefEmployeeIds = await _db.RftsCourseRefMember
                .AsNoTracking()
                .Select(m => m.EmployeeId)
                .Distinct()
                .ToListAsync(cancellationToken);
            courseRefSet = courseRefEmployeeIds.ToHashSet();
        }

        // The mirror gate for /emp-rfts-course-ref: an employee belongs to one
        // course, so anyone already booked onto another one is off the menu.
        // Members of the course being edited are kept, otherwise unchecking one
        // during an edit would make it unrecoverable without a reload.
        HashSet<int>? bookedElsewhereSet = null;
        if (filter?.ExcludeCourseRefMembers == true)
        {
            var bookedQuery = _db.RftsCourseRefMember.AsNoTracking();
            if (filter.CurrentCourseRefId is int currentCourseId)
                bookedQuery = bookedQuery.Where(m => m.RftsCourseRefId != currentCourseId);

            var bookedIds = await bookedQuery
                .Select(m => m.EmployeeId)
                .Distinct()
                .ToListAsync(cancellationToken);
            bookedElsewhereSet = bookedIds.ToHashSet();
        }

        var baseQuery = _db.EmployeeInfo
            .AsNoTracking()
            // NotApplicable is excluded alongside Yes: an exempt member will never
            // sit the training, so they must not surface in the course picker.
            .Where(e => (e.IsRFTSComplted == null || e.IsRFTSComplted == RftsStatus.No)
                     && e.PostingStatus != "ExMember");
        if (filter?.OrgId is int filterOrgId)
            baseQuery = baseQuery.Where(e => e.OrgId == filterOrgId);
        var pendingIds = (await baseQuery
            .Select(e => e.EmployeeID)
            .ToListAsync(cancellationToken))
            .Where(id => (courseRefSet == null || courseRefSet.Contains(id))
                      && (bookedElsewhereSet == null || !bookedElsewhereSet.Contains(id))
                      && !draftSet.Contains(id))
            .ToList();

        var pendingSet = pendingIds.ToHashSet();

        var query = _db.VwEmployeeSearchInfo
            .AsNoTracking()
            .Where(e => pendingSet.Contains(e.EmployeeID));

        // Optional text search (Name / Service ID / RAB ID) — does NOT short-circuit
        // when empty; the table view wants the full pending list by default.
        var rawQuery = (filter?.Query ?? string.Empty).Trim();
        if (rawQuery.Length > 0)
        {
            var like = "%" + rawQuery + "%";
            query = query.Where(e =>
                (e.FullNameEN != null && EF.Functions.Like(e.FullNameEN, like))
             || (e.ServiceId  != null && EF.Functions.Like(e.ServiceId,  like))
             || (e.RABID      != null && EF.Functions.Like(e.RABID,      like)));
        }

        // Typed filters. (OrgId is handled on the base EmployeeInfo query above.)
        if (filter?.MemberTypeId is int mtId)
            query = query.Where(e => e.MemberTypeId == mtId);
        if (filter?.RankId is int rankId)
            query = query.Where(e => e.RankId == rankId);
        // TradeIds (the collapsed "N/A" option → all per-Corps N/A trade codes) wins
        // over the single TradeId when supplied.
        if (filter?.TradeIds is { Count: > 0 } tradeIds)
            query = query.Where(e => e.TradeId != null && tradeIds.Contains(e.TradeId.Value));
        else if (filter?.TradeId is int tradeId)
            query = query.Where(e => e.TradeId == tradeId);
        if (filter?.JoiningDateFrom is DateOnly jFrom)
            query = query.Where(e => e.JoiningDate != null && e.JoiningDate >= jFrom);
        if (filter?.JoiningDateTo is DateOnly jTo)
            query = query.Where(e => e.JoiningDate != null && e.JoiningDate <= jTo);

        // Member-type access scope.
        if (allowedMemberTypeIds is { Count: > 0 })
        {
            var mtIds = allowedMemberTypeIds;
            query = query.Where(e => e.MemberTypeId != null && mtIds.Contains(e.MemberTypeId.Value));
        }

        query = query.OrderBy(e => e.FullNameEN);

        // Optional hard cap (filter.Take). When unset, return everything pending —
        // the FE table paginates client-side.
        if (filter?.Take is int take && take > 0)
            query = query.Take(take);

        var rows = await query.ToListAsync(cancellationToken);

        // Collapse duplicate view rows (the CommonCode joins occasionally resolve 1:N
        // for some employees). Rather than "first row wins" — which could keep a row
        // where Trade/Corps/Rank resolved to NULL and discard the populated one,
        // surfacing spurious "N/A" — keep the MOST COMPLETE row per employee.
        static int Completeness(EmployeeSearchInfo e)
        {
            var n = 0;
            if (!string.IsNullOrWhiteSpace(e.Trade)) n++;
            if (!string.IsNullOrWhiteSpace(e.Corps)) n++;
            if (!string.IsNullOrWhiteSpace(e.Rank)) n++;
            if (!string.IsNullOrWhiteSpace(e.MotherOrganization)) n++;
            return n;
        }

        var best = new Dictionary<int, EmployeeSearchInfo>(rows.Count);
        foreach (var row in rows)
        {
            if (!best.TryGetValue(row.EmployeeID, out var existing) || Completeness(row) > Completeness(existing))
                best[row.EmployeeID] = row;
        }

        // Preserve the original FullNameEN ordering.
        var seen = new HashSet<int>();
        var deduped = new List<EmployeeSearchInfo>(best.Count);
        foreach (var row in rows)
            if (seen.Add(row.EmployeeID)) deduped.Add(best[row.EmployeeID]);
        return deduped;
    }
}
