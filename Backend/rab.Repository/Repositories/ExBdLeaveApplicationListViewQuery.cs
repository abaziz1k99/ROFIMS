using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Model.Enums;
using rab.Models;

namespace Repositories;

public class ExBdLeaveApplicationListViewQuery : IExBdLeaveApplicationListViewQuery
{
    private readonly Entity _db;

    public ExBdLeaveApplicationListViewQuery(Entity db)
    {
        _db = db;
    }

    /// <summary>
    /// Applies the applicant-employee access scope to the list view query.
    /// Only invoked when <paramref name="applyScope"/> is true (a non-empty caller user id):
    ///   - member-type (FAIL-CLOSED): the applicant employee's MemberType must be in
    ///     <paramref name="allowedMemberTypeIds"/>. An empty/null allowlist excludes everything.
    ///   - org: when <paramref name="allowedEmployeeIds"/> is non-null, the applicant
    ///     EmployeeID must be in that set (null = unrestricted org access).
    /// Returns null when the caller has no member-type access (caller should return empty list).
    /// </summary>
    private IQueryable<ExBdLeaveApplicationListView> ApplyScope(
        IQueryable<ExBdLeaveApplicationListView> query,
        List<int> allowedMemberTypeIds,
        HashSet<int> allowedEmployeeIds,
        bool applyScope)
    {
        if (!applyScope)
            return query;

        // Member-type axis (fail-closed): empty allowlist → no access.
        if (allowedMemberTypeIds == null || allowedMemberTypeIds.Count == 0)
            return null;

        query = query.Where(v => _db.EmployeeInfo.Any(e =>
            e.EmployeeID == v.ApplicantEmployeeId
            && e.MemberType != null
            && allowedMemberTypeIds.Contains(e.MemberType.Value)));

        // Org axis: null = unrestricted (empty closure); otherwise restrict to resolved EmployeeIDs.
        if (allowedEmployeeIds != null)
            query = query.Where(v => allowedEmployeeIds.Contains(v.ApplicantEmployeeId));

        return query;
    }

    public async Task<List<ExBdLeaveApplicationListView>> GetAllAsync(List<int> allowedMemberTypeIds = null, HashSet<int> allowedEmployeeIds = null, bool applyScope = false, CancellationToken cancellationToken = default)
    {
        var query = _db.VwExBdLeaveApplicationList
            .AsNoTracking()
            .Where(v => !v.IsDeleted);

        query = ApplyScope(query, allowedMemberTypeIds, allowedEmployeeIds, applyScope);
        if (query == null)
            return new List<ExBdLeaveApplicationListView>();

        return await query
            .OrderByDescending(v => v.ExBdLeaveApplicationId)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<ExBdLeaveApplicationListView>> GetByDateRangeAsync(DateOnly fromDate, DateOnly toDate, List<int> allowedMemberTypeIds = null, HashSet<int> allowedEmployeeIds = null, bool applyScope = false, CancellationToken cancellationToken = default)
    {
        var query = _db.VwExBdLeaveApplicationList
            .AsNoTracking()
            .Where(v => !v.IsDeleted && v.ApplicationDate >= fromDate && v.ApplicationDate <= toDate);

        query = ApplyScope(query, allowedMemberTypeIds, allowedEmployeeIds, applyScope);
        if (query == null)
            return new List<ExBdLeaveApplicationListView>();

        return await query
            .OrderByDescending(v => v.ExBdLeaveApplicationId)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<ExBdLeaveApplicationListView>> GetByNoteSheetStatusAsync(string noteSheetStatus, List<int> allowedMemberTypeIds = null, HashSet<int> allowedEmployeeIds = null, bool applyScope = false, CancellationToken cancellationToken = default)
    {
        var query = _db.VwExBdLeaveApplicationList
            .AsNoTracking()
            .Where(v => !v.IsDeleted);

        if (string.Equals(noteSheetStatus, NoteSheetGenerationStatus.NotGenerated, StringComparison.OrdinalIgnoreCase))
            query = query.Where(v => v.NoteSheetId == null);
        else if (string.Equals(noteSheetStatus, NoteSheetGenerationStatus.Generated, StringComparison.OrdinalIgnoreCase))
            query = query.Where(v => v.NoteSheetId != null);

        query = ApplyScope(query, allowedMemberTypeIds, allowedEmployeeIds, applyScope);
        if (query == null)
            return new List<ExBdLeaveApplicationListView>();

        return await query
            .OrderByDescending(v => v.ExBdLeaveApplicationId)
            .ToListAsync(cancellationToken);
    }
}
