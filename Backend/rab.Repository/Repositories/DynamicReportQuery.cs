using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Repositories;

/// <summary>
/// Dynamic employee report repository. Reads from <c>vw_DynamicReportEmployee</c>
/// (one row per employee × address) and projects a Dictionary&lt;string,object&gt;
/// per row containing exactly the fields the caller asked for, plus the
/// atomic fields that any selected composite (personnel/address) needs to
/// render. Filtering, sorting, and paging happen at the SQL level; the
/// Dictionary projection happens in-memory after paging so the wire size
/// stays minimal without requiring runtime expression-tree building.
/// </summary>
public class DynamicReportQuery : IDynamicReportQuery
{
    private readonly Entity _db;

    public DynamicReportQuery(Entity db)
    {
        _db = db;
    }

    /// <summary>
    /// Resolves the set of EmployeeIDs reachable through the caller's org-tree
    /// closure via currently-active PreviousRABServiceInfo placements. Same
    /// recipe used at the top of GetAddressLocationReportAsync.
    /// </summary>
    public async Task<List<int>> ResolveAllowedEmployeeIdsAsync(
        List<int> allowedOrgNodeIds,
        CancellationToken cancellationToken = default)
    {
        if (allowedOrgNodeIds is null || allowedOrgNodeIds.Count == 0)
            return new List<int>();

        return await _db.PreviousRABServiceInfo.AsNoTracking()
            .Where(p => p.IsCurrentlyActive
                && (
                    (p.RABSubSectionCodeId != null && allowedOrgNodeIds.Contains(p.RABSubSectionCodeId.Value))
                 || (p.RABSectionCodeId    != null && allowedOrgNodeIds.Contains(p.RABSectionCodeId.Value))
                 || (p.RABSubBranchCodeId  != null && allowedOrgNodeIds.Contains(p.RABSubBranchCodeId.Value))
                 || (p.RABBranchCodeId     != null && allowedOrgNodeIds.Contains(p.RABBranchCodeId.Value))
                 || (p.RABWingCodeId       != null && allowedOrgNodeIds.Contains(p.RABWingCodeId.Value))
                 || (p.RABUnitCodeId       != null && allowedOrgNodeIds.Contains(p.RABUnitCodeId.Value))
                ))
            .Select(p => p.EmployeeID)
            .Distinct()
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Deceased counterpart to <see cref="ResolveAllowedEmployeeIdsAsync"/>.
    /// Matches each employee's MOST RECENT PreviousRABServiceInfo placement
    /// (highest PreviousRABServiceID), regardless of IsCurrentlyActive, against
    /// the org-tree closure. The active-only resolver would wrongly exclude
    /// deceased members whose placement was closed out at death.
    /// </summary>
    public async Task<List<int>> ResolveAllowedDeceasedEmployeeIdsAsync(
        List<int> allowedOrgNodeIds,
        CancellationToken cancellationToken = default)
    {
        if (allowedOrgNodeIds is null || allowedOrgNodeIds.Count == 0)
            return new List<int>();

        return await _db.PreviousRABServiceInfo.AsNoTracking()
            // Only consider each employee's latest placement row.
            .Where(p => p.PreviousRABServiceID == _db.PreviousRABServiceInfo
                .Where(x => x.EmployeeID == p.EmployeeID)
                .Max(x => x.PreviousRABServiceID))
            .Where(p =>
                   (p.RABSubSectionCodeId != null && allowedOrgNodeIds.Contains(p.RABSubSectionCodeId.Value))
                || (p.RABSectionCodeId    != null && allowedOrgNodeIds.Contains(p.RABSectionCodeId.Value))
                || (p.RABSubBranchCodeId  != null && allowedOrgNodeIds.Contains(p.RABSubBranchCodeId.Value))
                || (p.RABBranchCodeId     != null && allowedOrgNodeIds.Contains(p.RABBranchCodeId.Value))
                || (p.RABWingCodeId       != null && allowedOrgNodeIds.Contains(p.RABWingCodeId.Value))
                || (p.RABUnitCodeId       != null && allowedOrgNodeIds.Contains(p.RABUnitCodeId.Value)))
            .Select(p => p.EmployeeID)
            .Distinct()
            .ToListAsync(cancellationToken);
    }

    public async Task<DynamicEmployeeReportRepoResult> RunAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default)
    {
        // ── Effective columns: defaults, then expand composites ────────────
        var requested = request.Columns is { Count: > 0 }
            ? request.Columns
            : ReportFieldRegistry.GetDefaultVisible().Select(f => f.FieldKey).ToList();
        var effectiveColumns = EmployeeBaseRowProjector.ExpandColumns(requested);

        // ── Base query ─────────────────────────────────────────────────────
        var query = _db.VwDynamicReportEmployee.AsNoTracking().AsQueryable();
        query = ApplyIdSearch(query, request.IdSearchText);

        // PostingStatus filter — same semantics as address-location. Org-scope
        // restricted callers are forced onto Servings (the only status with a
        // current RAB placement to scope against).
        var postingStatus = orgScopeRestricted ? "Servings" : request.PostingStatusFilter;
        if (!string.IsNullOrWhiteSpace(postingStatus))
        {
            if (postingStatus == "Supernumerary")
            {
                query = query.Where(v =>
                    v.PostingStatus == "Supernumerary"
                    || v.PostingStatus == "Pending"
                    || v.PostingStatus == "PendingForJoining");
            }
            else
            {
                query = query.Where(v => v.PostingStatus == postingStatus);
            }
        }

        // Address-active filter — true is the default the UI sends; explicit
        // false/null disables the filter so address history rows appear.
        if (request.ActiveOnly.HasValue && request.ActiveOnly.Value)
        {
            query = query.Where(v => v.AddressActive == true);
        }

        // LocationType — "Permanent" / "Present" match both base + Spouse*
        // variants so a single chip on the UI maps to two stored values.
        if (!string.IsNullOrWhiteSpace(request.LocationTypeFilter))
        {
            var lt = request.LocationTypeFilter;
            query = lt switch
            {
                "Permanent" => query.Where(v => v.LocationType == "Permanent" || v.LocationType == "SpousePermanent"),
                "Present"   => query.Where(v => v.LocationType == "Present"   || v.LocationType == "SpousePresent"),
                _           => query.Where(v => v.LocationType == lt),
            };
        }

        // AddressOwner — "Self" means employee's own (FMID null/0); a numeric
        // value means a specific Relationship CodeId on the family member.
        if (!string.IsNullOrWhiteSpace(request.AddressOwnerFilter))
        {
            if (request.AddressOwnerFilter == "Self")
            {
                query = query.Where(v => v.FMID == null || v.FMID == 0);
            }
            else if (int.TryParse(request.AddressOwnerFilter, out var relId) && relId > 0)
            {
                query = query.Where(v => v.FMID != null && v.FMID > 0 && v.AddressOwnerRelationId == relId);
            }
        }

        if (allowedMemberTypeIds is { Count: > 0 })
        {
            var mtIds = allowedMemberTypeIds;
            query = query.Where(v => v.MemberTypeId.HasValue && mtIds.Contains(v.MemberTypeId.Value));
        }

        if (allowedEmployeeIds != null)
        {
            if (allowedEmployeeIds.Count == 0)
                query = query.Where(_ => false);
            else
                query = query.Where(v => allowedEmployeeIds.Contains(v.EmployeeID));
        }

        // ── User-supplied criteria ─────────────────────────────────────────
        if (request.Criteria != null)
        {
            foreach (var c in request.Criteria)
            {
                var def = ReportFieldRegistry.GetField(c.FieldKey);
                if (def == null || string.IsNullOrEmpty(def.EntityProperty)) continue;
                query = ApplyCriterion(query, def, c);
            }
        }

        // ── Sort: default (MotherOrg → Rank → Corps → Trade → ServiceId) ──
        // plus user overrides. RowKey is appended last for stable paging.
        query = ApplySort(query, request);

        // ── Page + project ─────────────────────────────────────────────────
        var total = await query.CountAsync(cancellationToken);
        if (total == 0)
        {
            return new DynamicEmployeeReportRepoResult
            {
                Items = new List<Dictionary<string, object>>(),
                TotalCount = 0,
                Columns = requested,
            };
        }

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        // 10000 hard upper bound — matches the report + dynamic-search caps.
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));

        var rows = await query.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);

        var items = rows.Select(r => ProjectRow(r, effectiveColumns)).ToList();
        // Address report sends the "remarks" column key; fill it from
        // AdditionalRemarksInfo (per employee, repeated across that employee's
        // address rows). Scoped to the page, only when the column is shown.
        if (request.Columns != null
            && request.Columns.Contains("remarks", StringComparer.OrdinalIgnoreCase)
            && items.Count > 0)
        {
            await EnrichAdditionalRemarksAsync(items, cancellationToken);
        }
        return new DynamicEmployeeReportRepoResult
        {
            Items = items,
            TotalCount = total,
            Columns = requested,
        };
    }

    /// <summary>
    /// Per-employee variant — reads from <c>vw_DynamicReportEmployeeBase</c>
    /// (no address join). Same field registry as <see cref="RunAsync"/>;
    /// address-only criteria (LocationType / AddressOwner / division /
    /// district / upazila / postOffice) are silently ignored since the
    /// base view doesn't carry those columns.
    /// </summary>
    public async Task<DynamicEmployeeReportRepoResult> RunEmployeeBaseAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default)
    {
        var requested = request.Columns is { Count: > 0 }
            ? request.Columns
            : ReportFieldRegistry.GetDefaultVisible().Select(f => f.FieldKey).ToList();
        var effectiveColumns = EmployeeBaseRowProjector.ExpandColumns(requested);

        var query = _db.VwDynamicReportEmployeeBase.AsNoTracking().AsQueryable();
        query = ApplyIdSearch(query, request.IdSearchText);

        // Supernumerary == unplaced (Supernumerary + Pending + PendingForJoining).
        // These employees have no RAB posting yet, so org-tree access control
        // can't filter them (AllowedEmployeeIds is built from
        // PreviousRABServiceInfo and would always exclude them). We still apply
        // member-type access — that's independent of placement.
        var isSupernumerary = string.Equals(request.PostingStatusFilter, "Supernumerary", StringComparison.Ordinal);

        // Org-tree status lock: restricted users only see "Servings" employees
        // in their scope. Supernumerary is the exception — let the caller's
        // requested status stand.
        var postingStatus = (orgScopeRestricted && !isSupernumerary)
            ? "Servings"
            : request.PostingStatusFilter;
        if (!string.IsNullOrWhiteSpace(postingStatus))
        {
            if (postingStatus == "Supernumerary")
            {
                query = query.Where(v =>
                    v.PostingStatus == "Supernumerary"
                    || v.PostingStatus == "Pending"
                    || v.PostingStatus == "PendingForJoining");
            }
            else
            {
                query = query.Where(v => v.PostingStatus == postingStatus);
            }
        }

        if (allowedMemberTypeIds is { Count: > 0 })
        {
            var mtIds = allowedMemberTypeIds;
            query = query.Where(v => v.MemberTypeId.HasValue && mtIds.Contains(v.MemberTypeId.Value));
        }

        // Skip the org-tree scope entirely for supernumerary queries.
        if (!isSupernumerary && allowedEmployeeIds != null)
        {
            if (allowedEmployeeIds.Count == 0)
                query = query.Where(_ => false);
            else
                query = query.Where(v => allowedEmployeeIds.Contains(v.EmployeeID));
        }

        if (request.Criteria != null)
        {
            foreach (var c in request.Criteria)
            {
                var def = ReportFieldRegistry.GetField(c.FieldKey);
                if (def == null || string.IsNullOrEmpty(def.EntityProperty)) continue;
                query = ApplyEmployeeBaseCriterion(query, def, c);
            }
        }

        var ordered = ApplyEmployeeBaseOrder(query, request);

        var total = await query.CountAsync(cancellationToken);
        if (total == 0)
        {
            // Run a second pass with ONLY the user-supplied criteria — no
            // access-scope, member-type, or posting-status filters. If
            // anything matches, the filtered-empty result is a permission
            // issue; otherwise it's a real not-found. Costs at most one
            // extra indexed lookup when the filtered result is already
            // empty.
            var unrestricted = _db.VwDynamicReportEmployeeBase.AsNoTracking().AsQueryable();
            unrestricted = ApplyIdSearch(unrestricted, request.IdSearchText);
            if (request.Criteria != null)
            {
                foreach (var c in request.Criteria)
                {
                    var def = ReportFieldRegistry.GetField(c.FieldKey);
                    if (def == null || string.IsNullOrEmpty(def.EntityProperty)) continue;
                    unrestricted = ApplyEmployeeBaseCriterion(unrestricted, def, c);
                }
            }
            var unrestrictedHasMatches = await unrestricted.AnyAsync(cancellationToken);
            return new DynamicEmployeeReportRepoResult
            {
                Items = new List<Dictionary<string, object>>(),
                TotalCount = 0,
                Columns = requested,
                UnrestrictedHasMatches = unrestrictedHasMatches,
            };
        }

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));

        var rows = await ordered.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);
        var items = rows.Select(r => EmployeeBaseRowProjector.ProjectRow(r, effectiveColumns)).ToList();

        // Education-report-only enrichment. The "educationSubjects" column is
        // each employee's actual subjects aggregated from EducationInfo — it
        // isn't on the shared base view. To avoid burdening every other
        // employee-overview report, this runs as a single extra indexed query
        // scoped to just THIS page's employees, and ONLY when the column was
        // requested (only the Education report ever asks for it).
        if (request.Columns != null
            && request.Columns.Contains("educationSubjects", StringComparer.OrdinalIgnoreCase)
            && rows.Count > 0)
        {
            // Scope the subjects to the picked qualification (educationAnyMatch
            // → EducationInfo.ExamName) so the column shows the subject(s) of
            // THAT qualification's record(s) — not every subject the employee
            // ever studied. No qualification picked → show all subjects.
            var qualificationIds = request.Criteria?
                .Where(c => string.Equals(c.FieldKey, "educationAnyMatch", StringComparison.OrdinalIgnoreCase))
                .SelectMany(c => (c.IdValues ?? new List<int>())
                    .Concat(c.IdValue.HasValue ? new[] { c.IdValue.Value } : Array.Empty<int>()))
                .Distinct()
                .ToList();

            await EnrichEducationSubjectsAsync(items, rows, qualificationIds, cancellationToken);
        }

        // "rmks" is each employee's AdditionalRemarksInfo entries concatenated with
        // "1. / 2. / ..." numbering (no number when there's a single remark). Like
        // educationSubjects, it's kept off the shared base view and filled by one
        // indexed query scoped to this page's employees — only when requested.
        if (request.Columns != null
            && request.Columns.Contains("rmks", StringComparer.OrdinalIgnoreCase)
            && rows.Count > 0)
        {
            await EnrichAdditionalRemarksAsync(items, cancellationToken);
        }

        // Combined all-remarks column (member-type / RAB-unit report): present
        // status + inter-posting joining + leave + temp-move + additional, from
        // vw_MemberAllRemarks. Page-scoped, only when requested.
        if (request.Columns != null
            && request.Columns.Contains("allRemarks", StringComparer.OrdinalIgnoreCase)
            && rows.Count > 0)
        {
            await EnrichAllRemarksAsync(items, cancellationToken);
        }

        // Division / District / Upazila / Post Office are registered against the
        // address view (vw_DynamicReportEmployee), not this per-employee base view,
        // so the projector can't resolve them. Fill them from the employee's own
        // Permanent address — page-scoped, only when one of them is requested.
        if (request.Columns != null
            && rows.Count > 0
            && AddressColumnKeys.Any(k => request.Columns.Contains(k, StringComparer.OrdinalIgnoreCase)))
        {
            await EnrichPermanentAddressAsync(items, cancellationToken);
        }

        return new DynamicEmployeeReportRepoResult
        {
            Items = items,
            TotalCount = total,
            Columns = requested,
            // Filtered result is non-empty, so the flag is moot — keep it
            // true so callers don't accidentally read "not found" when
            // there's clearly data.
            UnrestrictedHasMatches = true,
        };
    }

    /// <summary>
    /// Shared unit/member seniority prefix. Callers append their own date,
    /// service-id and child-record keys before pagination.
    /// </summary>
    private IOrderedQueryable<T> ApplyMemberSeniority<T>(
        IQueryable<T> query, DynamicReportRequest request, bool includeCorpsAndTrade = true)
        where T : class
    {
        IOrderedQueryable<T> leading = null;
        if (string.Equals(request.ReportOrder, "UnitSeniority", StringComparison.OrdinalIgnoreCase))
        {
            leading = query
                .OrderBy(v => _db.CommonCode
                    .Where(c => c.CodeId == EF.Property<int?>(v, nameof(DynamicReportEmployeeBaseView.RABUnitId)))
                    .Select(c => c.SortOrder).FirstOrDefault() ?? int.MaxValue)
                // Unit id keeps units with equal/missing SortOrder together.
                .ThenBy(v => EF.Property<int?>(v, nameof(DynamicReportEmployeeBaseView.RABUnitId)) ?? int.MaxValue);
        }

        if (string.Equals(request.NominalRollSeniority, "RankSeniority", StringComparison.OrdinalIgnoreCase))
        {
            Expression<Func<T, int>> rankKey;
            if (typeof(T).GetProperty(nameof(DynamicReportEmployeeBaseView.RabRankId)) != null)
            {
                rankKey = v => _db.CommonCode
                    .Where(c => c.CodeId == EF.Property<int?>(v, nameof(DynamicReportEmployeeBaseView.RabRankId)))
                    .Select(c => c.SortOrder).FirstOrDefault() ?? int.MaxValue;
            }
            else
            {
                // Resolve exactly the same equivalent rank as vw_DynamicSearchEmployee:
                // first mapping by mapping SortOrder, then EquivalentNameID. This is
                // a scalar lookup, so older views need no new columns or extra rows.
                rankKey = v => _db.CommonCode
                    .Where(c => c.CodeId == _db.RankEquivalent
                        .Where(r => r.MotherOrgRankId == EF.Property<int?>(v, nameof(DynamicReportEmployeeBaseView.ArmyRankId)))
                        .OrderBy(r => r.SortOrder).ThenBy(r => r.EquivalentNameID)
                        .Select(r => (int?)r.EquivalentNameID).FirstOrDefault())
                    .Select(c => c.SortOrder).FirstOrDefault() ?? int.MaxValue;
            }
            leading = leading == null ? query.OrderBy(rankKey) : leading.ThenBy(rankKey);
        }

        Expression<Func<T, int?>> organizationKey = v => _db.MotherOrg
            .Where(m => m.OrgId == EF.Property<int?>(v, nameof(DynamicReportEmployeeBaseView.MotherOrganizationId)))
            .Select(m => m.SortOrder).FirstOrDefault();
        leading = leading == null ? query.OrderBy(organizationKey) : leading.ThenBy(organizationKey);
        leading = leading.ThenBy(v => _db.CommonCode
            .Where(c => c.CodeId == EF.Property<int?>(v, nameof(DynamicReportEmployeeBaseView.ArmyRankId)))
            .Select(c => c.SortOrder).FirstOrDefault());

        if (includeCorpsAndTrade)
        {
            leading = leading
                .ThenBy(v => _db.CommonCode
                    .Where(c => c.CodeId == EF.Property<int?>(v, nameof(DynamicReportEmployeeBaseView.CorpsId)))
                    .Select(c => c.SortOrder).FirstOrDefault())
                .ThenBy(v => _db.CommonCode
                    .Where(c => c.CodeId == EF.Property<int?>(v, nameof(DynamicReportEmployeeBaseView.TradeId)))
                    .Select(c => c.SortOrder).FirstOrDefault());
        }
        return leading;
    }

    private IOrderedQueryable<DynamicReportEmployeeBaseView> ApplyEmployeeBaseOrder(
        IQueryable<DynamicReportEmployeeBaseView> query, DynamicReportRequest request)
        => ApplyMemberSeniority(query, request)
            .ThenBy(v => v.ServiceId)
            .ThenBy(v => v.EmployeeID);

    private IOrderedQueryable<DynamicReportNearHomeView> ApplyNearHomeOrder(
        IQueryable<DynamicReportNearHomeView> query, DynamicReportRequest request)
        => ApplyMemberSeniority(query, request)
            .ThenBy(v => v.ServiceId)
            .ThenBy(v => v.EmployeeID);

    private IOrderedQueryable<DynamicReportNearHomeView> ApplyRankWiseOrder(
        IQueryable<DynamicReportNearHomeView> query, DynamicReportRequest request)
        => ApplyMemberSeniority(query, request)
            .ThenBy(v => v.ServiceId)
            .ThenBy(v => v.EmployeeID);

    private IOrderedQueryable<DynamicReportJoiningLeaveView> ApplyJoiningLeaveOrder(
        IQueryable<DynamicReportJoiningLeaveView> query, DynamicReportRequest request)
        => ApplyMemberSeniority(query, request)
            .ThenBy(v => v.JoiningLeaveTo)
            .ThenBy(v => v.ServiceId)
            .ThenBy(v => v.RowKey);

    private IOrderedQueryable<DynamicReportMovementView> ApplyMovementOrder(
        IQueryable<DynamicReportMovementView> query, DynamicReportRequest request)
        => ApplyMemberSeniority(query, request)
            .ThenBy(v => v.DateOfRelease)
            .ThenBy(v => v.ServiceId)
            .ThenBy(v => v.RowKey);

    private IOrderedQueryable<DynamicReportLeaveView> ApplyLeaveOrder(
        IQueryable<DynamicReportLeaveView> query, DynamicReportRequest request)
        => ApplyMemberSeniority(query, request)
            .ThenBy(v => v.LeaveTo)
            .ThenBy(v => v.ServiceId)
            .ThenBy(v => v.LeaveApplicationId);

    private IOrderedQueryable<DynamicReportPresentStatusView> ApplyPresentStatusOrder(
        IQueryable<DynamicReportPresentStatusView> query, DynamicReportRequest request)
        => ApplyMemberSeniority(query, request)
            .ThenByDescending(v => v.PresentStatusDate)
            .ThenBy(v => v.ServiceId)
            .ThenBy(v => v.EmployeeID);

    private IOrderedQueryable<DynamicReportPunishmentView> ApplyPunishmentOrder(
        IQueryable<DynamicReportPunishmentView> query, DynamicReportRequest request)
        => ApplyMemberSeniority(query, request)
            .ThenByDescending(v => v.PunishmentDateRAB)
            .ThenBy(v => v.ServiceId)
            .ThenBy(v => v.RowKey);

    private IOrderedQueryable<DynamicReportEmployeeBaseView> ApplyRftsOrder(
        IQueryable<DynamicReportEmployeeBaseView> query, DynamicReportRequest request)
        => ApplyMemberSeniority(query, request)
            .ThenBy(v => v.NameEnglish)
            .ThenBy(v => v.EmployeeID);

    private IOrderedQueryable<DynamicReportEmployeeCourseView> ApplyEmployeeCourseOrder(
        IQueryable<DynamicReportEmployeeCourseView> query, DynamicReportRequest request)
        => ApplyMemberSeniority(query, request, includeCorpsAndTrade: false)
            .ThenBy(v => v.ServiceId)
            .ThenBy(v => v.EmployeeID)
            .ThenByDescending(v => v.CourseDateFrom)
            .ThenBy(v => v.CourseId);

    private IOrderedQueryable<DynamicReportEmployeeEducationView> ApplyEmployeeEducationOrder(
        IQueryable<DynamicReportEmployeeEducationView> query, DynamicReportRequest request)
        => ApplyMemberSeniority(query, request, includeCorpsAndTrade: false)
            .ThenBy(v => v.ServiceId)
            .ThenBy(v => v.EmployeeID)
            .ThenByDescending(v => v.PassingYear)
            .ThenBy(v => v.EducationId);

    private IOrderedQueryable<DynamicReportFamilyMemberView> ApplyFamilyOrder(
        IQueryable<DynamicReportFamilyMemberView> query, DynamicReportRequest request)
        => ApplyMemberSeniority(query, request)
            .ThenBy(v => v.ServiceId)
            .ThenBy(v => v.EmployeeID)
            .ThenBy(v => v.RelationId)
            .ThenBy(v => v.FMID);

    private IOrderedQueryable<DynamicReportLongStayView> ApplyLongStayOrder(
        IQueryable<DynamicReportLongStayView> query, DynamicReportRequest request, bool relieverJoinedOnly)
    {
        var bySeniority = ApplyMemberSeniority(query, request);

        // Report-specific date tie-break: Stay-After-Reliever ranks by when the
        // reliever joined; the plain long-stay roll ranks by the member's own
        // joining date. Id is the stable final tie-break either way.
        return relieverJoinedOnly
            ? bySeniority
                .ThenBy(v => v.RelieverJoiningDate)
                .ThenBy(v => v.ServiceId)
                .ThenBy(v => v.EmployeeID)
            : bySeniority
                .ThenBy(v => v.JoiningDate)
                .ThenBy(v => v.ServiceId)
                .ThenBy(v => v.EmployeeID);
    }

    /// <summary>
    /// Fills the "educationSubjects"/"educationSubjectsBN" keys on the already
    /// projected page rows with each employee's distinct subjects, comma-joined.
    /// One indexed query over EducationInfo scoped to the current page's
    /// employees — kept out of the shared base view so other reports are
    /// unaffected. Called only when the Education report requests the column.
    /// </summary>
    private async Task EnrichEducationSubjectsAsync(
        List<Dictionary<string, object>> items,
        List<DynamicReportEmployeeBaseView> rows,
        List<int> qualificationIds,
        CancellationToken cancellationToken)
    {
        var empIds = rows.Select(r => r.EmployeeID).Distinct().ToList();
        var scopeToQualification = qualificationIds is { Count: > 0 };

        // Pull (employee, subject EN/BN) pairs for the page, then aggregate
        // in memory — SQL Server's STRING_AGG has no LINQ translation and the
        // page is small (<= one page of rows), so this is cheap. When a
        // qualification was picked, restrict to that qualification's records.
        var pairs = await (
            from ei in _db.EducationInfo.AsNoTracking()
            where ei.SubjectName != null
                && empIds.Contains(ei.EmployeeId)
                && (!scopeToQualification || (ei.ExamName != null && qualificationIds.Contains(ei.ExamName.Value)))
            join cc in _db.CommonCode on ei.SubjectName equals (int?)cc.CodeId
            where cc.CodeType == "EducationSubject"
            select new { ei.EmployeeId, cc.CodeValueEN, cc.CodeValueBN }
        ).ToListAsync(cancellationToken);

        var byEmp = pairs
            .GroupBy(p => p.EmployeeId)
            .ToDictionary(
                g => g.Key,
                g => new
                {
                    En = string.Join(", ", g.Select(x => x.CodeValueEN).Where(s => !string.IsNullOrWhiteSpace(s)).Distinct()),
                    Bn = string.Join(", ", g.Select(x => x.CodeValueBN).Where(s => !string.IsNullOrWhiteSpace(s)).Distinct())
                });

        foreach (var item in items)
        {
            if (item.TryGetValue("employeeId", out var idObj) && idObj is int empId && byEmp.TryGetValue(empId, out var agg))
            {
                item["educationSubjects"] = agg.En;
                item["educationSubjectsBN"] = agg.Bn;
            }
            else
            {
                item["educationSubjects"] = "";
                item["educationSubjectsBN"] = "";
            }
        }
    }

    /// <summary>
    /// Fills the "rmks" key on the already-projected page rows with each
    /// employee's AdditionalRemarksInfo entries, oldest first, each prefixed with
    /// a "• " bullet on its own line. A single remark is emitted without a bullet.
    /// Confidential remarks (IsConfidential = 1) are excluded from reports.
    /// One indexed query over the EmployeeID FK scoped to the current page —
    /// kept out of the shared base view so other reports are unaffected.
    /// Called only when the report requests the "rmks" column.
    /// </summary>
    private async Task EnrichAdditionalRemarksAsync(
        List<Dictionary<string, object>> items,
        CancellationToken cancellationToken)
    {
        // EmployeeID is derived from each projected row's always-present
        // "employeeId" key, so this works for every employee-overview report
        // regardless of its source view.
        var empIds = items
            .Select(i => i.TryGetValue("employeeId", out var o) && o is int id ? id : 0)
            .Where(id => id != 0)
            .Distinct()
            .ToList();
        if (empIds.Count == 0) return;

        // STRING_AGG has no LINQ translation and the page is small, so pull the
        // rows and number/join them in memory.
        var remarks = await _db.AdditionalRemarksInfo
            .AsNoTracking()
            .Where(a => empIds.Contains(a.EmployeeID)
                && !a.IsConfidential
                && a.AdditionalRemarks != null
                && a.AdditionalRemarks != "")
            .OrderBy(a => a.EmployeeID)
            .ThenBy(a => a.AdditionalRemarksId)
            .Select(a => new { a.EmployeeID, a.AdditionalRemarks })
            .ToListAsync(cancellationToken);

        var byEmp = remarks
            .GroupBy(a => a.EmployeeID)
            .ToDictionary(
                g => g.Key,
                g =>
                {
                    var texts = g.Select(x => x.AdditionalRemarks.Trim())
                                 .Where(t => t.Length > 0)
                                 .ToList();
                    if (texts.Count == 0) return string.Empty;
                    if (texts.Count == 1) return texts[0];
                    return string.Join("\n", texts.Select(t => $"• {t}"));
                });

        foreach (var item in items)
        {
            item["rmks"] = item.TryGetValue("employeeId", out var idObj) && idObj is int empId
                && byEmp.TryGetValue(empId, out var text)
                ? text
                : "";
        }
    }

    /// <summary>
    /// Fills "allRemarks"/"allRemarksBN" on the page rows with the combined remark
    /// set from vw_MemberAllRemarks — present status, inter-posting joining, leave,
    /// temporary move order and additional remarks, each on its own line. EN and BN
    /// variants are built separately (AdditionalRemarks is language-neutral). One
    /// indexed query scoped to this page's employees; only when the column is asked.
    /// </summary>
    private async Task EnrichAllRemarksAsync(
        List<Dictionary<string, object>> items,
        CancellationToken cancellationToken)
    {
        var empIds = items
            .Select(i => i.TryGetValue("employeeId", out var o) && o is int id ? id : 0)
            .Where(id => id != 0)
            .Distinct()
            .ToList();
        if (empIds.Count == 0) return;

        var rows = await _db.VwMemberAllRemarks
            .AsNoTracking()
            .Where(r => empIds.Contains(r.EmployeeId))
            .ToListAsync(cancellationToken);
        var byEmp = rows.ToDictionary(r => r.EmployeeId);

        // A lone remark reads fine bare. Two or more stacked in a narrow cell run
        // together with no visible boundary (worst in Bangla, where the script has
        // no capitals to mark a new line), so bullet them once there is more than one.
        static string JoinLines(params string[] parts)
        {
            var lines = parts.Where(p => !string.IsNullOrWhiteSpace(p)).ToList();
            return lines.Count <= 1
                ? string.Join("\n", lines)
                : string.Join("\n", lines.Select(l => "• " + l.Trim()));
        }

        foreach (var item in items)
        {
            string en = "", bn = "";
            if (item.TryGetValue("employeeId", out var idObj) && idObj is int empId
                && byEmp.TryGetValue(empId, out var r))
            {
                en = JoinLines(r.PresentStatusRemark, r.PostedOutRemark, r.InterPostingJoiningRemark, r.LeaveRemark, r.MoveOrderRemark, r.OfficeOrderRemark, r.RTURemark, r.AdditionalRemarks);
                bn = JoinLines(r.PresentStatusRemarkBN, r.PostedOutRemarkBN, r.InterPostingJoiningRemarkBN, r.LeaveRemarkBN, r.MoveOrderRemarkBN, r.OfficeOrderRemarkBN, r.RTURemarkBN, r.AdditionalRemarks);
            }
            item["allRemarks"] = en;
            item["allRemarksBN"] = bn;
        }
    }

    private static readonly string[] AddressColumnKeys = { "division", "district", "upazila", "postOffice" };

    /// <summary>
    /// Fills "division"/"district"/"upazila"/"postOffice" (+ "BN") on the page rows
    /// from each employee's own (FMID null/0) Permanent AddressInfo row, preferring
    /// an active one. The base view is one row per employee with no address join,
    /// so these can't be projected from it. One query scoped to this page's
    /// employees plus one CommonCode lookup; only when an address column is asked.
    /// </summary>
    private async Task EnrichPermanentAddressAsync(
        List<Dictionary<string, object>> items,
        CancellationToken cancellationToken)
    {
        var empIds = items
            .Select(i => i.TryGetValue("employeeId", out var o) && o is int id ? id : 0)
            .Where(id => id != 0)
            .Distinct()
            .ToList();
        if (empIds.Count == 0) return;

        var addresses = await _db.AddressInfo
            .AsNoTracking()
            .Where(a => empIds.Contains(a.EmployeeID)
                && (a.FMID == null || a.FMID == 0)
                && a.LocationType == "Permanent")
            .Select(a => new { a.EmployeeID, a.AddressId, a.Active, a.DivisionType, a.DistrictType, a.ThanaType, a.PostOfficeType })
            .ToListAsync(cancellationToken);

        // Active first, then the most recently created row.
        var byEmp = addresses
            .GroupBy(a => a.EmployeeID)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(a => a.Active).ThenByDescending(a => a.AddressId).First());

        var codeIds = byEmp.Values
            .SelectMany(a => new[] { a.DivisionType, a.DistrictType, a.ThanaType, a.PostOfficeType })
            .Where(id => id.HasValue)
            .Select(id => id.Value)
            .Distinct()
            .ToList();
        var codes = codeIds.Count == 0
            ? new Dictionary<int, (string En, string Bn)>()
            : (await _db.CommonCode
                .AsNoTracking()
                .Where(c => codeIds.Contains(c.CodeId))
                .Select(c => new { c.CodeId, c.CodeValueEN, c.CodeValueBN })
                .ToListAsync(cancellationToken))
                .ToDictionary(c => c.CodeId, c => (En: c.CodeValueEN ?? "", Bn: c.CodeValueBN ?? c.CodeValueEN ?? ""));

        void Put(Dictionary<string, object> item, string key, int? codeId)
        {
            var hit = codeId.HasValue && codes.TryGetValue(codeId.Value, out var v) ? v : ("", "");
            item[key] = hit.Item1;
            item[key + "BN"] = hit.Item2;
        }

        foreach (var item in items)
        {
            var addr = item.TryGetValue("employeeId", out var idObj) && idObj is int empId
                && byEmp.TryGetValue(empId, out var a) ? a : null;
            Put(item, "division", addr?.DivisionType);
            Put(item, "district", addr?.DistrictType);
            Put(item, "upazila", addr?.ThanaType);
            Put(item, "postOffice", addr?.PostOfficeType);
        }
    }

    /// <summary>
    /// Builds an OR-chain predicate: the employee's Awards CSV contains ANY of the
    /// picked decoration CodeIds, each matched with ',' padding so "1" never matches
    /// "12" / "21". Constructed as an expression tree (not <c>ids.Any(...)</c>) so it
    /// reliably translates to a single SQL <c>WHERE (csv LIKE …) OR (csv LIKE …)</c>.
    /// Mirrors the single-value <c>AwardsMatchId</c> padded-contains match.
    /// </summary>
    private static Expression<Func<DynamicReportEmployeeBaseView, bool>> AwardsAnyMatchPredicate(
        IReadOnlyList<int> ids)
    {
        var v = Expression.Parameter(typeof(DynamicReportEmployeeBaseView), "v");
        var csv = Expression.Property(v, nameof(DynamicReportEmployeeBaseView.AwardsCodeIds));
        var concat = typeof(string).GetMethod(nameof(string.Concat), new[] { typeof(string), typeof(string), typeof(string) });
        var contains = typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) });
        // "," + csv + ","  — reused across all OR terms.
        var padded = Expression.Call(concat, Expression.Constant(","), csv, Expression.Constant(","));
        Expression any = null;
        foreach (var id in ids)
        {
            var term = Expression.Call(padded, contains, Expression.Constant("," + id + ","));
            any = any == null ? term : Expression.OrElse(any, term);
        }
        // ids is guaranteed non-empty by the caller (IdValues.Count > 0).
        var body = Expression.AndAlso(
            Expression.NotEqual(csv, Expression.Constant(null, typeof(string))),
            any);
        return Expression.Lambda<Func<DynamicReportEmployeeBaseView, bool>>(body, v);
    }

    /// <summary>
    /// Toolbar quick-search — keep rows whose ServiceId OR RABID EXACTLY equals
    /// the term. Identifier fields use exact match (consistent with the dynamic
    /// criterion engine) so searching RAB ID "1234" doesn't also surface
    /// "12345"/"123456". Generic over the report views: every vw_DynamicReport*
    /// entity exposes both columns, resolved via EF.Property so one helper
    /// serves all.
    /// </summary>
    private static IQueryable<T> ApplyIdSearch<T>(IQueryable<T> query, string idSearchText) where T : class
    {
        var term = idSearchText?.Trim();
        if (string.IsNullOrWhiteSpace(term)) return query;
        return query.Where(v =>
            EF.Property<string>(v, "ServiceId") == term
            || EF.Property<string>(v, "RABID") == term);
    }

    // Instance method (not static) — the courseAnyMatch criterion reads
    // CourseInfo through _db.
    private IQueryable<DynamicReportEmployeeBaseView> ApplyEmployeeBaseCriterion(
        IQueryable<DynamicReportEmployeeBaseView> query,
        ReportFieldDefinition def,
        DynamicSearchCriterion c)
    {
        var prop = def.EntityProperty;
        switch (def.FieldType)
        {
            case ReportFieldType.Text when !string.IsNullOrWhiteSpace(c.TextValue):
                return prop switch
                {
                    // Identifier fields use EXACT match — searching by RAB ID
                    // "1234" must not also surface "12345"/"123456".
                    "RABID"        => query.Where(v => v.RABID == c.TextValue),
                    "ServiceId"    => query.Where(v => v.ServiceId == c.TextValue),
                    // NID matches BOTH the current NID and the pre-Smart NID-Old
                    // (PersonalInfo.NidOld) — one input box, both columns, exact.
                    "NID"          => query.Where(v => v.NID == c.TextValue || v.NIDOld == c.TextValue),
                    // Names + free-text fields stay on partial match for usability.
                    "NameEnglish"  => query.Where(v => v.NameEnglish != null && v.NameEnglish.Contains(c.TextValue)),
                    "NameBangla"   => query.Where(v => v.NameBangla != null && v.NameBangla.Contains(c.TextValue)),
                    "MobileNo"     => query.Where(v => v.MobileNo != null && v.MobileNo.Contains(c.TextValue)),
                    "Email"        => query.Where(v => v.Email != null && v.Email.Contains(c.TextValue)),
                    "BloodGroup"   => query.Where(v => v.BloodGroup != null && v.BloodGroup.Trim() == c.TextValue.Trim()),
                    "TradeRemarks" => query.Where(v => v.TradeRemarks != null && v.TradeRemarks.Contains(c.TextValue)),
                    "PostingStatus"=> query.Where(v => v.PostingStatus == c.TextValue),
                    _ => query
                };

            // Multi-value variant — match if the row's FK is IN the list.
            // Used by Corps / Trade reports' "N/A" bundle (one UI option
            // collapses several CommonCode rows). Checked BEFORE the
            // single-value ExactId case so IdValues wins when both are set.
            case ReportFieldType.ExactId when c.IdValues != null && c.IdValues.Count > 0:
            {
                var ids = c.IdValues;
                return prop switch
                {
                    "CorpsId"               => query.Where(v => v.CorpsId != null && ids.Contains(v.CorpsId.Value)),
                    "TradeId"               => query.Where(v => v.TradeId != null && ids.Contains(v.TradeId.Value)),
                    "MotherOrganizationId"  => query.Where(v => v.MotherOrganizationId != null && ids.Contains(v.MotherOrganizationId.Value)),
                    "ArmyRankId"            => query.Where(v => v.ArmyRankId != null && ids.Contains(v.ArmyRankId.Value)),
                    "AppointmentId"         => query.Where(v => v.AppointmentId != null && ids.Contains(v.AppointmentId.Value)),
                    "MemberTypeId"          => query.Where(v => v.MemberTypeId != null && ids.Contains(v.MemberTypeId.Value)),
                    "MotherUnitId"          => query.Where(v => v.MotherUnitId != null && ids.Contains(v.MotherUnitId.Value)),
                    "RABUnitId"             => query.Where(v => v.RABUnitId != null && ids.Contains(v.RABUnitId.Value)),
                    "RABWingId"             => query.Where(v => v.RABWingId != null && ids.Contains(v.RABWingId.Value)),
                    // Cascading org-tree node — match the picked node id against
                    // any of the six placement levels (ids are globally unique).
                    "RABOrgNodeAny"         => query.Where(v =>
                        (v.RABUnitId != null && ids.Contains(v.RABUnitId.Value))
                        || (v.RABWingId != null && ids.Contains(v.RABWingId.Value))
                        || (v.RABBranchId != null && ids.Contains(v.RABBranchId.Value))
                        || (v.RABSubBranchId != null && ids.Contains(v.RABSubBranchId.Value))
                        || (v.RABSectionId != null && ids.Contains(v.RABSectionId.Value))
                        || (v.RABSubSectionId != null && ids.Contains(v.RABSubSectionId.Value))),
                    "OfficerTypeId"         => query.Where(v => v.OfficerTypeId != null && ids.Contains(v.OfficerTypeId.Value)),
                    // Same-name batches can have distinct codes per mother org.
                    // EXISTS keeps one row per employee and filters before paging.
                    "EmployeeBatchMatchId" => query.Where(v =>
                        _db.EmployeeInfo.Any(e => e.EmployeeID == v.EmployeeID
                            && e.Batch.HasValue && ids.Contains(e.Batch.Value))),
                    // "Employee's ArmyRank is equivalent to ANY of the picked
                    // RAB rank tiers" — multi-value form of the single-id case
                    // below; still one EXISTS against RankEquivalent.
                    "RabRankEquivalentMatchId" => query.Where(v =>
                        v.ArmyRankId != null
                        && _db.RankEquivalent.Any(r =>
                            ids.Contains(r.EquivalentNameID)
                            && r.MotherOrgRankId == v.ArmyRankId.Value)),
                    // "Any education matches one of the picked subjects" —
                    // EXISTS against EducationInfo on SubjectName.
                    "EducationSubjectMatchId" => query.Where(v =>
                        _db.EducationInfo.Any(ei =>
                            ei.EmployeeId == v.EmployeeID
                            && ei.SubjectName != null
                            && ids.Contains(ei.SubjectName.Value))),
                    // "Any education matches one of the picked board/university
                    // types" — EXISTS against EducationInfo on InstituteType.
                    "EducationBoardMatchId" => query.Where(v =>
                        _db.EducationInfo.Any(ei =>
                            ei.EmployeeId == v.EmployeeID
                            && ei.InstituteType != null
                            && ids.Contains(ei.InstituteType.Value))),
                    // "Any education matches one of the picked institutions" —
                    // EXISTS against EducationInfo on InstituteName.
                    "EducationInstitutionMatchId" => query.Where(v =>
                        _db.EducationInfo.Any(ei =>
                            ei.EmployeeId == v.EmployeeID
                            && ei.InstituteName != null
                            && ids.Contains(ei.InstituteName.Value))),
                    // "Any education matches one of the picked departments/groups"
                    // — EXISTS against EducationInfo on DepartmentName.
                    "EducationDepartmentMatchId" => query.Where(v =>
                        _db.EducationInfo.Any(ei =>
                            ei.EmployeeId == v.EmployeeID
                            && ei.DepartmentName != null
                            && ids.Contains(ei.DepartmentName.Value))),
                    // "Employee's Awards CSV contains ANY of the picked decoration
                    // CodeIds" — OR-chain of ',' padded LIKE checks (a single WHERE;
                    // separate .Where() calls would AND instead of OR).
                    "AwardsMatchId" => query.Where(AwardsAnyMatchPredicate(ids)),
                    _ => query
                };
            }

            case ReportFieldType.ExactId when c.IdValue.HasValue && c.IdValue.Value > 0:
                return prop switch
                {
                    "PrefixId"              => query.Where(v => v.PrefixId == c.IdValue.Value),
                    "AppointmentId"         => query.Where(v => v.AppointmentId == c.IdValue.Value),
                    "MemberTypeId"          => query.Where(v => v.MemberTypeId == c.IdValue.Value),
                    "MotherOrganizationId"  => query.Where(v => v.MotherOrganizationId == c.IdValue.Value),
                    "ArmyRankId"            => query.Where(v => v.ArmyRankId == c.IdValue.Value),
                    "CorpsId"               => query.Where(v => v.CorpsId == c.IdValue.Value),
                    "TradeId"               => query.Where(v => v.TradeId == c.IdValue.Value),
                    "GenderId"              => query.Where(v => v.GenderId == c.IdValue.Value),
                    "MotherUnitId"          => query.Where(v => v.MotherUnitId == c.IdValue.Value),
                    "RABUnitId"             => query.Where(v => v.RABUnitId == c.IdValue.Value),
                    "ReligionId"            => query.Where(v => v.ReligionId == c.IdValue.Value),
                    "MaritalStatusId"       => query.Where(v => v.MaritalStatusId == c.IdValue.Value),
                    "OfficerTypeId"         => query.Where(v => v.OfficerTypeId == c.IdValue.Value),
                    "EmployeeBatchMatchId" => query.Where(v =>
                        _db.EmployeeInfo.Any(e => e.EmployeeID == v.EmployeeID
                            && e.Batch == c.IdValue.Value)),
                    "RABWingId"             => query.Where(v => v.RABWingId == c.IdValue.Value),
                    // Cascading org-tree node — see multi-value case above.
                    "RABOrgNodeAny"         => query.Where(v =>
                        v.RABUnitId == c.IdValue.Value
                        || v.RABWingId == c.IdValue.Value
                        || v.RABBranchId == c.IdValue.Value
                        || v.RABSubBranchId == c.IdValue.Value
                        || v.RABSectionId == c.IdValue.Value
                        || v.RABSubSectionId == c.IdValue.Value),
                    // Personal/Professional Qualification ...Id columns are now CSV of
                    // CommonCode ids (multi-select) — match membership, ',' padded.
                    "PersonalQualificationId"     => query.Where(v =>
                        v.PersonalQualificationId != null
                        && ("," + v.PersonalQualificationId + ",").Contains("," + c.IdValue.Value + ",")),
                    "ProfessionalQualificationId" => query.Where(v =>
                        v.ProfessionalQualificationId != null
                        && ("," + v.ProfessionalQualificationId + ",").Contains("," + c.IdValue.Value + ",")),
                    // CSV-membership match — pad both sides with ',' so a
                    // search for CodeId "1" doesn't match "12" / "21" / "121".
                    "SpecialQualificationMatchId" => query.Where(v =>
                        v.SpecialQualifications != null
                        && ("," + v.SpecialQualifications + ",").Contains("," + c.IdValue.Value + ",")),
                    // Gallantry Award / Decoration — PersonalInfo.Awards CSV of
                    // CommonCode ids; same ',' padded membership match.
                    "AwardsMatchId" => query.Where(v =>
                        v.AwardsCodeIds != null
                        && ("," + v.AwardsCodeIds + ",").Contains("," + c.IdValue.Value + ",")),
                    // "Employee's ArmyRank is equivalent to the picked RAB
                    // rank tier" — EXISTS against RankEquivalent. EF
                    // translates to an indexed subquery on EquivalentNameID.
                    "RabRankEquivalentMatchId" => query.Where(v =>
                        v.ArmyRankId != null
                        && _db.RankEquivalent.Any(r =>
                            r.EquivalentNameID == c.IdValue.Value
                            && r.MotherOrgRankId == v.ArmyRankId.Value)),
                    // "Any course matches X" — subquery against CourseInfo
                    // rather than a column on the base view. EF translates
                    // the .Contains() into an EXISTS, indexed by CourseName.
                    "CourseAnyMatchId"      => query.Where(v =>
                        _db.CourseInfo.Any(ci =>
                            ci.EmployeeId == v.EmployeeID
                            && ci.CourseName == c.IdValue.Value)),
                    // Same pattern for "any education matches X" — EXISTS
                    // against EducationInfo on the picked ExamName.
                    "EducationAnyMatchId"   => query.Where(v =>
                        _db.EducationInfo.Any(ei =>
                            ei.EmployeeId == v.EmployeeID
                            && ei.ExamName == c.IdValue.Value)),
                    // Single-subject variant of EducationSubjectMatchId.
                    "EducationSubjectMatchId" => query.Where(v =>
                        _db.EducationInfo.Any(ei =>
                            ei.EmployeeId == v.EmployeeID
                            && ei.SubjectName == c.IdValue.Value)),
                    "EducationBoardMatchId" => query.Where(v =>
                        _db.EducationInfo.Any(ei =>
                            ei.EmployeeId == v.EmployeeID
                            && ei.InstituteType == c.IdValue.Value)),
                    "EducationInstitutionMatchId" => query.Where(v =>
                        _db.EducationInfo.Any(ei =>
                            ei.EmployeeId == v.EmployeeID
                            && ei.InstituteName == c.IdValue.Value)),
                    "EducationDepartmentMatchId" => query.Where(v =>
                        _db.EducationInfo.Any(ei =>
                            ei.EmployeeId == v.EmployeeID
                            && ei.DepartmentName == c.IdValue.Value)),
                    _ => query
                };

            case ReportFieldType.DateRange:
                if (c.DateFrom.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"                            => query.Where(v => v.DOB              >= c.DateFrom.Value),
                        "DateOfCommission"               => query.Where(v => v.DateOfCommission >= c.DateFrom.Value),
                        "DateOfJoiningInServiceTraining" => query.Where(v => v.DateOfJoiningInServiceTraining >= c.DateFrom.Value),
                        "JoiningDate"                    => query.Where(v => v.JoiningDate      >= c.DateFrom.Value),
                        "RABServiceFrom"                 => query.Where(v => v.RABServiceFrom   >= c.DateFrom.Value),
                        "RABServiceTo"                   => query.Where(v => v.RABServiceTo     >= c.DateFrom.Value),
                        _ => query
                    };
                }
                if (c.DateTo.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"                            => query.Where(v => v.DOB              <= c.DateTo.Value),
                        "DateOfCommission"               => query.Where(v => v.DateOfCommission <= c.DateTo.Value),
                        "DateOfJoiningInServiceTraining" => query.Where(v => v.DateOfJoiningInServiceTraining <= c.DateTo.Value),
                        "JoiningDate"                    => query.Where(v => v.JoiningDate      <= c.DateTo.Value),
                        "RABServiceFrom"                 => query.Where(v => v.RABServiceFrom   <= c.DateTo.Value),
                        "RABServiceTo"                   => query.Where(v => v.RABServiceTo     <= c.DateTo.Value),
                        _ => query
                    };
                }
                return query;

            default:
                return query;
        }
    }

    /// <summary>
    /// Deceased-cardinality variant. Reads from <c>vw_DynamicReportDeceased</c>
    /// (vw_DynamicReportEmployeeBase + baked-in active 'Deceased' filter +
    /// DateOfDeath / DeceasedReason / LastUnit) and resolves field definitions
    /// from <see cref="DeceasedReportFieldRegistry"/>. Posting-status filtering
    /// is intentionally NOT applied — deceased members are rarely "Servings",
    /// so forcing a status would empty the list. Org-tree scope (via the
    /// deceased most-recent-placement resolver) and member-type scope still
    /// apply, per the access decision for this report.
    /// </summary>
    public async Task<DynamicEmployeeReportRepoResult> RunDeceasedAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default)
    {
        var requested = request.Columns is { Count: > 0 }
            ? request.Columns
            : DeceasedReportFieldRegistry.GetDefaultVisible().Select(f => f.FieldKey).ToList();
        var effectiveColumns = ExpandDeceasedColumns(requested);

        var query = _db.VwDynamicReportDeceased.AsNoTracking().AsQueryable();

        // NOTE: no PostingStatus filter — see method summary.

        if (allowedMemberTypeIds is { Count: > 0 })
        {
            var mtIds = allowedMemberTypeIds;
            query = query.Where(v => v.MemberTypeId.HasValue && mtIds.Contains(v.MemberTypeId.Value));
        }

        if (allowedEmployeeIds != null)
        {
            if (allowedEmployeeIds.Count == 0)
                query = query.Where(_ => false);
            else
                query = query.Where(v => allowedEmployeeIds.Contains(v.EmployeeID));
        }

        if (request.Criteria != null)
        {
            foreach (var c in request.Criteria)
            {
                var def = DeceasedReportFieldRegistry.GetField(c.FieldKey);
                if (def == null || string.IsNullOrEmpty(def.EntityProperty)) continue;
                query = ApplyDeceasedCriterion(query, def, c);
            }
        }

        // Default order: most recent death first, then ServiceId, then a stable
        // EmployeeID tie-break — mirrors the legacy Death Member report ordering.
        IOrderedQueryable<DynamicReportDeceasedView> ordered = query
            .OrderByDescending(v => v.DateOfDeath)
            .ThenBy(v => v.ServiceId)
            .ThenBy(v => v.EmployeeID);

        var total = await query.CountAsync(cancellationToken);
        if (total == 0)
        {
            // Second pass with ONLY the user criteria (no access/member-type
            // scope) to tell "no permission" apart from "none deceased match".
            var unrestricted = _db.VwDynamicReportDeceased.AsNoTracking().AsQueryable();
            if (request.Criteria != null)
            {
                foreach (var c in request.Criteria)
                {
                    var def = DeceasedReportFieldRegistry.GetField(c.FieldKey);
                    if (def == null || string.IsNullOrEmpty(def.EntityProperty)) continue;
                    unrestricted = ApplyDeceasedCriterion(unrestricted, def, c);
                }
            }
            var unrestrictedHasMatches = await unrestricted.AnyAsync(cancellationToken);
            return new DynamicEmployeeReportRepoResult
            {
                Items = new List<Dictionary<string, object>>(),
                TotalCount = 0,
                Columns = requested,
                UnrestrictedHasMatches = unrestrictedHasMatches,
            };
        }

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));

        var rows = await ordered.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);
        var items = rows.Select(r => ProjectDeceasedRow(r, effectiveColumns)).ToList();
        if (request.Columns != null
            && request.Columns.Contains("rmks", StringComparer.OrdinalIgnoreCase)
            && items.Count > 0)
        {
            await EnrichAdditionalRemarksAsync(items, cancellationToken);
        }
        return new DynamicEmployeeReportRepoResult
        {
            Items = items,
            TotalCount = total,
            Columns = requested,
            UnrestrictedHasMatches = true,
        };
    }

    private static List<string> ExpandDeceasedColumns(IEnumerable<string> requested)
    {
        var result = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var key in requested)
        {
            var def = DeceasedReportFieldRegistry.GetField(key);
            if (def == null) continue;
            if (def.UnderlyingFields != null)
            {
                foreach (var u in def.UnderlyingFields)
                {
                    if (seen.Add(u)) result.Add(u);
                }
            }
            if (seen.Add(def.FieldKey)) result.Add(def.FieldKey);
        }
        return result;
    }

    private static readonly Dictionary<string, PropertyInfo> _deceasedPropCache =
        typeof(DynamicReportDeceasedView)
            .GetProperties()
            .ToDictionary(p => p.Name, StringComparer.Ordinal);

    private static Dictionary<string, object> ProjectDeceasedRow(
        DynamicReportDeceasedView row,
        List<string> columnKeys)
    {
        var result = new Dictionary<string, object>(columnKeys.Count + 2);
        // Always emit identity for client-side disambiguation + member-type
        // permission checks, independent of column choice.
        result["employeeId"]   = row.EmployeeID;
        result["memberTypeId"] = row.MemberTypeId;
        foreach (var key in columnKeys)
        {
            var def = DeceasedReportFieldRegistry.GetField(key);
            if (def == null) continue;
            var displayProp = def.DisplayProperty ?? def.EntityProperty;
            if (string.IsNullOrEmpty(displayProp)) continue;
            if (_deceasedPropCache.TryGetValue(displayProp, out var prop))
                result[key] = prop.GetValue(row);
            if (!string.IsNullOrEmpty(def.DisplayPropertyBN)
                && _deceasedPropCache.TryGetValue(def.DisplayPropertyBN, out var propBN))
            {
                result[key + "BN"] = propBN.GetValue(row);
            }
        }
        return result;
    }

    private static IQueryable<DynamicReportDeceasedView> ApplyDeceasedCriterion(
        IQueryable<DynamicReportDeceasedView> query,
        ReportFieldDefinition def,
        DynamicSearchCriterion c)
    {
        var prop = def.EntityProperty;
        switch (def.FieldType)
        {
            case ReportFieldType.Text when !string.IsNullOrWhiteSpace(c.TextValue):
                return prop switch
                {
                    "RABID"          => query.Where(v => v.RABID == c.TextValue),
                    "ServiceId"      => query.Where(v => v.ServiceId == c.TextValue),
                    "NID"            => query.Where(v => v.NID == c.TextValue || v.NIDOld == c.TextValue),
                    "NameEnglish"    => query.Where(v => v.NameEnglish != null && v.NameEnglish.Contains(c.TextValue)),
                    "NameBangla"     => query.Where(v => v.NameBangla != null && v.NameBangla.Contains(c.TextValue)),
                    "MobileNo"       => query.Where(v => v.MobileNo != null && v.MobileNo.Contains(c.TextValue)),
                    "Email"          => query.Where(v => v.Email != null && v.Email.Contains(c.TextValue)),
                    "BloodGroup"     => query.Where(v => v.BloodGroup != null && v.BloodGroup.Trim() == c.TextValue.Trim()),
                    "TradeRemarks"   => query.Where(v => v.TradeRemarks != null && v.TradeRemarks.Contains(c.TextValue)),
                    "PostingStatus"  => query.Where(v => v.PostingStatus == c.TextValue),
                    "LastUnit"       => query.Where(v => v.LastUnit != null && v.LastUnit.Contains(c.TextValue)),
                    "DeceasedReason" => query.Where(v => v.DeceasedReason != null && v.DeceasedReason.Contains(c.TextValue)),
                    _ => query
                };

            case ReportFieldType.ExactId when c.IdValues != null && c.IdValues.Count > 0:
            {
                var ids = c.IdValues;
                return prop switch
                {
                    "CorpsId"               => query.Where(v => v.CorpsId != null && ids.Contains(v.CorpsId.Value)),
                    "TradeId"               => query.Where(v => v.TradeId != null && ids.Contains(v.TradeId.Value)),
                    "MotherOrganizationId"  => query.Where(v => v.MotherOrganizationId != null && ids.Contains(v.MotherOrganizationId.Value)),
                    "ArmyRankId"            => query.Where(v => v.ArmyRankId != null && ids.Contains(v.ArmyRankId.Value)),
                    "AppointmentId"         => query.Where(v => v.AppointmentId != null && ids.Contains(v.AppointmentId.Value)),
                    "MemberTypeId"          => query.Where(v => v.MemberTypeId != null && ids.Contains(v.MemberTypeId.Value)),
                    "MotherUnitId"          => query.Where(v => v.MotherUnitId != null && ids.Contains(v.MotherUnitId.Value)),
                    "RABUnitId"             => query.Where(v => v.RABUnitId != null && ids.Contains(v.RABUnitId.Value)),
                    "RABOrgNodeAny"         => query.Where(v => (v.RABUnitId != null && ids.Contains(v.RABUnitId.Value)) || (v.RABWingId != null && ids.Contains(v.RABWingId.Value)) || (v.RABBranchId != null && ids.Contains(v.RABBranchId.Value)) || (v.RABSubBranchId != null && ids.Contains(v.RABSubBranchId.Value)) || (v.RABSectionId != null && ids.Contains(v.RABSectionId.Value)) || (v.RABSubSectionId != null && ids.Contains(v.RABSubSectionId.Value))),
                    "OfficerTypeId"         => query.Where(v => v.OfficerTypeId != null && ids.Contains(v.OfficerTypeId.Value)),
                    _ => query
                };
            }

            case ReportFieldType.ExactId when c.IdValue.HasValue && c.IdValue.Value > 0:
                return prop switch
                {
                    "PrefixId"              => query.Where(v => v.PrefixId == c.IdValue.Value),
                    "AppointmentId"         => query.Where(v => v.AppointmentId == c.IdValue.Value),
                    "MemberTypeId"          => query.Where(v => v.MemberTypeId == c.IdValue.Value),
                    "MotherOrganizationId"  => query.Where(v => v.MotherOrganizationId == c.IdValue.Value),
                    "ArmyRankId"            => query.Where(v => v.ArmyRankId == c.IdValue.Value),
                    "CorpsId"               => query.Where(v => v.CorpsId == c.IdValue.Value),
                    "TradeId"               => query.Where(v => v.TradeId == c.IdValue.Value),
                    "GenderId"              => query.Where(v => v.GenderId == c.IdValue.Value),
                    "MotherUnitId"          => query.Where(v => v.MotherUnitId == c.IdValue.Value),
                    "RABUnitId"             => query.Where(v => v.RABUnitId == c.IdValue.Value),
                    "RABOrgNodeAny"         => query.Where(v => v.RABUnitId == c.IdValue.Value || v.RABWingId == c.IdValue.Value || v.RABBranchId == c.IdValue.Value || v.RABSubBranchId == c.IdValue.Value || v.RABSectionId == c.IdValue.Value || v.RABSubSectionId == c.IdValue.Value),
                    "ReligionId"            => query.Where(v => v.ReligionId == c.IdValue.Value),
                    "MaritalStatusId"       => query.Where(v => v.MaritalStatusId == c.IdValue.Value),
                    "OfficerTypeId"         => query.Where(v => v.OfficerTypeId == c.IdValue.Value),
                    _ => query
                };

            case ReportFieldType.DateRange:
                if (c.DateFrom.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"                            => query.Where(v => v.DOB              >= c.DateFrom.Value),
                        "DateOfCommission"               => query.Where(v => v.DateOfCommission >= c.DateFrom.Value),
                        "DateOfJoiningInServiceTraining" => query.Where(v => v.DateOfJoiningInServiceTraining >= c.DateFrom.Value),
                        "JoiningDate"                    => query.Where(v => v.JoiningDate      >= c.DateFrom.Value),
                        "RABServiceFrom"                 => query.Where(v => v.RABServiceFrom   >= c.DateFrom.Value),
                        "RABServiceTo"                   => query.Where(v => v.RABServiceTo     >= c.DateFrom.Value),
                        "DateOfDeath"                    => query.Where(v => v.DateOfDeath      >= c.DateFrom.Value),
                        _ => query
                    };
                }
                if (c.DateTo.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"                            => query.Where(v => v.DOB              <= c.DateTo.Value),
                        "DateOfCommission"               => query.Where(v => v.DateOfCommission <= c.DateTo.Value),
                        "DateOfJoiningInServiceTraining" => query.Where(v => v.DateOfJoiningInServiceTraining <= c.DateTo.Value),
                        "JoiningDate"                    => query.Where(v => v.JoiningDate      <= c.DateTo.Value),
                        "RABServiceFrom"                 => query.Where(v => v.RABServiceFrom   <= c.DateTo.Value),
                        "RABServiceTo"                   => query.Where(v => v.RABServiceTo     <= c.DateTo.Value),
                        "DateOfDeath"                    => query.Where(v => v.DateOfDeath      <= c.DateTo.Value),
                        _ => query
                    };
                }
                return query;

            default:
                return query;
        }
    }

    /// <summary>
    /// Long-stay-cardinality variant (one row per employee). Backs BOTH the
    /// "Stay over (N) Years" and "Stay After Reliever Joined" reports — their
    /// distinguishing filters ride on the request. "Duration of Stay" is
    /// computed client-side from joiningInRab, so there is no such column here.
    /// </summary>
    public async Task<DynamicEmployeeReportRepoResult> RunLongStayAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default)
    {
        var requested = request.Columns is { Count: > 0 }
            ? request.Columns
            : LongStayReportFieldRegistry.GetDefaultVisible().Select(f => f.FieldKey).ToList();
        var effectiveColumns = ExpandLongStayColumns(requested);

        var query = _db.VwDynamicReportLongStay.AsNoTracking().AsQueryable();
        query = ApplyIdSearch(query, request.IdSearchText);

        // These are inherently "Servings" reports; restricted callers are
        // locked to Servings, others may pass a status (defaults to Servings
        // from the frontend).
        var postingStatus = orgScopeRestricted ? "Servings" : request.PostingStatusFilter;
        if (!string.IsNullOrWhiteSpace(postingStatus))
        {
            if (postingStatus == "Supernumerary")
            {
                query = query.Where(v =>
                    v.PostingStatus == "Supernumerary"
                    || v.PostingStatus == "Pending"
                    || v.PostingStatus == "PendingForJoining");
            }
            else
            {
                query = query.Where(v => v.PostingStatus == postingStatus);
            }
        }

        if (allowedMemberTypeIds is { Count: > 0 })
        {
            var mtIds = allowedMemberTypeIds;
            query = query.Where(v => v.MemberTypeId.HasValue && mtIds.Contains(v.MemberTypeId.Value));
        }

        if (allowedEmployeeIds != null)
        {
            if (allowedEmployeeIds.Count == 0)
                query = query.Where(_ => false);
            else
                query = query.Where(v => allowedEmployeeIds.Contains(v.EmployeeID));
        }

        // ── Report-specific filters ───────────────────────────────────────
        // A posting record with no PostingUnitId is a half-entered row: the member has
        // not actually been posted out anywhere, so all three posted-out modes below
        // exclude it. New Posting Person List is deliberately exempt — it is driven by
        // pending joinee-detail rows, not by the posting unit.
        //
        // Stay-After-Reliever: reliever has actually joined RAB.
        // PostedOutRecordId != null is logically implied (a reliever only exists
        // when the member was posted out) but stated first so the optimizer prunes
        // to the small posted-out set via the indexed posting record BEFORE
        // resolving the reliever cascade — the same cheap, fast entry point that
        // makes Stand Release (PostedOutRecordId != null) fast.
        var relieverJoinedOnly = request.RelieverJoinedOnly == true;
        if (relieverJoinedOnly)
            query = query.Where(v => v.PostedOutRecordId != null && v.PostedOutUnitId != null && v.RelieverEmployeeIdInEmployeeInfo != null);

        // Stay-After-Reliever (inverse): a reliever HAS been named on the
        // posting (RelieverServiceId resolved from the joinee-detail row), but
        // that reliever's (ServiceId + MotherOrg + Prefix) is NOT in EmployeeInfo
        // — i.e. the reliever has not actually joined RAB
        // (RelieverEmployeeIdInEmployeeInfo IS NULL).
        // PostedOutRecordId != null is logically implied (RelieverServiceId comes
        // from a joinee-detail row, which only exists for posted-out members) but
        // stated first so the optimizer prunes via the indexed posting record.
        if (request.RelieverNotJoinedOnly == true)
            query = query.Where(v => v.PostedOutRecordId != null && v.PostedOutUnitId != null && v.RelieverServiceId != null && v.RelieverEmployeeIdInEmployeeInfo == null);

        // Stand Release: members who can actually be released now. That means they were
        // genuinely posted out (posting unit set), they are not themselves an ex-member,
        // and one of the two things that frees them has happened:
        //   • বিমোচক ব্যতীত বদলি — transferred without a reliever, so there is nobody to
        //     wait for; the flag alone releases them, or
        //   • a reliever has actually joined RAB (resolved to an EmployeeInfo row) AND
        //     that reliever has not since become an ex-member — a reliever who has left
        //     never really relieved anyone.
        // A named-but-not-yet-joined reliever does NOT qualify; that is the separate
        // "Member Stay Reliever Not Joined" mode.
        if (request.PostedOutAllOnly == true)
            query = query.Where(v => v.PostedOutRecordId != null
                                  && v.PostedOutUnitId != null
                                  && v.PostingStatus != "ExMember"
                                  && (v.IsTransferWithoutReliever == true
                                      || (v.RelieverEmployeeIdInEmployeeInfo != null
                                          && v.RelieverPostingStatus != "ExMember")));

        // All Posted Out: every genuinely posted-out member, with OR without a
        // reliever. Only two things are required — a posting unit (so the member
        // really was posted out somewhere) and the member not being an ex-member.
        // Reliever state is deliberately ignored; that is what separates this from
        // Stand Release above.
        if (request.AllPostedOutOnly == true)
            query = query.Where(v => v.PostedOutRecordId != null
                                  && v.PostedOutUnitId != null
                                  && v.PostingStatus != "ExMember");

        // New Posting Person List: latest joinee-detail row is pending new-joinee
        // data entry (IsAddedInNewJoineeDataEntry = false).
        if (request.NewPostingPendingOnly == true)
            query = query.Where(v => v.JoineeEntryAdded == false);

        // Long-Stay: RAB tenure ≥ N years/months (JoiningDate ≤ threshold).
        if (request.MinStayValue.HasValue && request.MinStayValue.Value > 0)
        {
            var n = request.MinStayValue.Value;
            var isMonths = string.Equals(request.MinStayUnit, "Months", StringComparison.OrdinalIgnoreCase);
            var today = DateOnly.FromDateTime(DateTime.Today);
            var threshold = isMonths ? today.AddMonths(-n) : today.AddYears(-n);
            query = query.Where(v => v.JoiningDate != null && v.JoiningDate.Value <= threshold);
        }

        if (request.Criteria != null)
        {
            foreach (var c in request.Criteria)
            {
                var def = LongStayReportFieldRegistry.GetField(c.FieldKey);
                if (def == null || string.IsNullOrEmpty(def.EntityProperty)) continue;
                query = ApplyLongStayCriterion(query, def, c);
            }
        }

        var ordered = ApplyLongStayOrder(query, request, relieverJoinedOnly);

        var total = await query.CountAsync(cancellationToken);
        if (total == 0)
        {
            return new DynamicEmployeeReportRepoResult
            {
                Items = new List<Dictionary<string, object>>(),
                TotalCount = 0,
                Columns = requested,
            };
        }

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));

        var rows = await ordered.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);
        var items = rows.Select(r => ProjectLongStayRow(r, effectiveColumns)).ToList();
        if (request.Columns != null
            && request.Columns.Contains("rmks", StringComparer.OrdinalIgnoreCase)
            && items.Count > 0)
        {
            await EnrichAdditionalRemarksAsync(items, cancellationToken);
        }
        // Use the member-type report's combined EN/BN remarks when requested.
        if (requested.Contains("allRemarks", StringComparer.OrdinalIgnoreCase)
            && items.Count > 0)
        {
            await EnrichAllRemarksAsync(items, cancellationToken);
        }
        return new DynamicEmployeeReportRepoResult
        {
            Items = items,
            TotalCount = total,
            Columns = requested,
        };
    }

    private static List<string> ExpandLongStayColumns(IEnumerable<string> requested)
    {
        var result = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var key in requested)
        {
            var def = LongStayReportFieldRegistry.GetField(key);
            if (def == null) continue;
            if (def.UnderlyingFields != null)
            {
                foreach (var u in def.UnderlyingFields)
                {
                    if (seen.Add(u)) result.Add(u);
                }
            }
            if (seen.Add(def.FieldKey)) result.Add(def.FieldKey);
        }
        return result;
    }

    private static readonly Dictionary<string, PropertyInfo> _longStayPropCache =
        typeof(DynamicReportLongStayView)
            .GetProperties()
            .ToDictionary(p => p.Name, StringComparer.Ordinal);

    private static Dictionary<string, object> ProjectLongStayRow(
        DynamicReportLongStayView row,
        List<string> columnKeys)
    {
        var result = new Dictionary<string, object>(columnKeys.Count + 2);
        result["employeeId"]   = row.EmployeeID;
        result["memberTypeId"] = row.MemberTypeId;
        foreach (var key in columnKeys)
        {
            var def = LongStayReportFieldRegistry.GetField(key);
            if (def == null) continue;
            var displayProp = def.DisplayProperty ?? def.EntityProperty;
            if (string.IsNullOrEmpty(displayProp)) continue;
            if (_longStayPropCache.TryGetValue(displayProp, out var prop))
                result[key] = prop.GetValue(row);
            if (!string.IsNullOrEmpty(def.DisplayPropertyBN)
                && _longStayPropCache.TryGetValue(def.DisplayPropertyBN, out var propBN))
            {
                result[key + "BN"] = propBN.GetValue(row);
            }
        }
        return result;
    }

    // Instance (not static) — the rabRankEquivalent sentinel needs _db to
    // EXISTS against RankEquivalent.
    private IQueryable<DynamicReportLongStayView> ApplyLongStayCriterion(
        IQueryable<DynamicReportLongStayView> query,
        ReportFieldDefinition def,
        DynamicSearchCriterion c)
    {
        var prop = def.EntityProperty;
        switch (def.FieldType)
        {
            case ReportFieldType.Text when !string.IsNullOrWhiteSpace(c.TextValue):
                return prop switch
                {
                    "RABID"            => query.Where(v => v.RABID == c.TextValue),
                    "ServiceId"        => query.Where(v => v.ServiceId == c.TextValue),
                    "NID"              => query.Where(v => v.NID == c.TextValue || v.NIDOld == c.TextValue),
                    "NameEnglish"      => query.Where(v => v.NameEnglish != null && v.NameEnglish.Contains(c.TextValue)),
                    "NameBangla"       => query.Where(v => v.NameBangla != null && v.NameBangla.Contains(c.TextValue)),
                    "MobileNo"         => query.Where(v => v.MobileNo != null && v.MobileNo.Contains(c.TextValue)),
                    "Email"            => query.Where(v => v.Email != null && v.Email.Contains(c.TextValue)),
                    "BloodGroup"       => query.Where(v => v.BloodGroup != null && v.BloodGroup.Trim() == c.TextValue.Trim()),
                    "TradeRemarks"     => query.Where(v => v.TradeRemarks != null && v.TradeRemarks.Contains(c.TextValue)),
                    "PostingStatus"    => query.Where(v => v.PostingStatus == c.TextValue),
                    "RABUnit"          => query.Where(v => v.RABUnit != null && v.RABUnit.Contains(c.TextValue)),
                    "PostedOutUnit"    => query.Where(v => v.PostedOutUnit != null && v.PostedOutUnit.Contains(c.TextValue)),
                    "RelieverServiceId"=> query.Where(v => v.RelieverServiceId == c.TextValue),
                    "OrderFormat"      => query.Where(v => v.OrderFormat == c.TextValue),
                    _ => query
                };

            case ReportFieldType.ExactId when c.IdValues != null && c.IdValues.Count > 0:
            {
                var ids = c.IdValues;
                return prop switch
                {
                    "CorpsId"               => query.Where(v => v.CorpsId != null && ids.Contains(v.CorpsId.Value)),
                    "TradeId"               => query.Where(v => v.TradeId != null && ids.Contains(v.TradeId.Value)),
                    "MotherOrganizationId"  => query.Where(v => v.MotherOrganizationId != null && ids.Contains(v.MotherOrganizationId.Value)),
                    "ArmyRankId"            => query.Where(v => v.ArmyRankId != null && ids.Contains(v.ArmyRankId.Value)),
                    "AppointmentId"         => query.Where(v => v.AppointmentId != null && ids.Contains(v.AppointmentId.Value)),
                    "MemberTypeId"          => query.Where(v => v.MemberTypeId != null && ids.Contains(v.MemberTypeId.Value)),
                    "MotherUnitId"          => query.Where(v => v.MotherUnitId != null && ids.Contains(v.MotherUnitId.Value)),
                    "RABUnitId"             => query.Where(v => v.RABUnitId != null && ids.Contains(v.RABUnitId.Value)),
                    "RABOrgNodeAny"         => query.Where(v => (v.RABUnitId != null && ids.Contains(v.RABUnitId.Value)) || (v.RABWingId != null && ids.Contains(v.RABWingId.Value)) || (v.RABBranchId != null && ids.Contains(v.RABBranchId.Value)) || (v.RABSubBranchId != null && ids.Contains(v.RABSubBranchId.Value)) || (v.RABSectionId != null && ids.Contains(v.RABSectionId.Value)) || (v.RABSubSectionId != null && ids.Contains(v.RABSubSectionId.Value))),
                    "OfficerTypeId"         => query.Where(v => v.OfficerTypeId != null && ids.Contains(v.OfficerTypeId.Value)),
                    // "Employee's ArmyRank is equivalent to ANY of the picked
                    // RAB rank tiers" — EXISTS against RankEquivalent.
                    "RabRankEquivalentMatchId" => query.Where(v =>
                        v.ArmyRankId != null
                        && _db.RankEquivalent.Any(r =>
                            ids.Contains(r.EquivalentNameID)
                            && r.MotherOrgRankId == v.ArmyRankId.Value)),
                    _ => query
                };
            }

            case ReportFieldType.ExactId when c.IdValue.HasValue && c.IdValue.Value > 0:
                return prop switch
                {
                    "PrefixId"              => query.Where(v => v.PrefixId == c.IdValue.Value),
                    "AppointmentId"         => query.Where(v => v.AppointmentId == c.IdValue.Value),
                    "MemberTypeId"          => query.Where(v => v.MemberTypeId == c.IdValue.Value),
                    "MotherOrganizationId"  => query.Where(v => v.MotherOrganizationId == c.IdValue.Value),
                    "ArmyRankId"            => query.Where(v => v.ArmyRankId == c.IdValue.Value),
                    "CorpsId"               => query.Where(v => v.CorpsId == c.IdValue.Value),
                    "TradeId"               => query.Where(v => v.TradeId == c.IdValue.Value),
                    "GenderId"              => query.Where(v => v.GenderId == c.IdValue.Value),
                    "MotherUnitId"          => query.Where(v => v.MotherUnitId == c.IdValue.Value),
                    "RABUnitId"             => query.Where(v => v.RABUnitId == c.IdValue.Value),
                    "RABOrgNodeAny"         => query.Where(v => v.RABUnitId == c.IdValue.Value || v.RABWingId == c.IdValue.Value || v.RABBranchId == c.IdValue.Value || v.RABSubBranchId == c.IdValue.Value || v.RABSectionId == c.IdValue.Value || v.RABSubSectionId == c.IdValue.Value),
                    "ReligionId"            => query.Where(v => v.ReligionId == c.IdValue.Value),
                    "MaritalStatusId"       => query.Where(v => v.MaritalStatusId == c.IdValue.Value),
                    "OfficerTypeId"         => query.Where(v => v.OfficerTypeId == c.IdValue.Value),
                    // Single-tier form of the multi-value case above.
                    "RabRankEquivalentMatchId" => query.Where(v =>
                        v.ArmyRankId != null
                        && _db.RankEquivalent.Any(r =>
                            r.EquivalentNameID == c.IdValue.Value
                            && r.MotherOrgRankId == v.ArmyRankId.Value)),
                    _ => query
                };

            case ReportFieldType.DateRange:
                if (c.DateFrom.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"                => query.Where(v => v.DOB              >= c.DateFrom.Value),
                        "DateOfCommission"   => query.Where(v => v.DateOfCommission >= c.DateFrom.Value),
                        "JoiningDate"        => query.Where(v => v.JoiningDate      >= c.DateFrom.Value),
                        "RABServiceFrom"     => query.Where(v => v.RABServiceFrom   >= c.DateFrom.Value),
                        "RABServiceTo"       => query.Where(v => v.RABServiceTo     >= c.DateFrom.Value),
                        "PostingOrderDate"   => query.Where(v => v.PostingOrderDate >= c.DateFrom.Value),
                        "PossibleReleaseDate"=> query.Where(v => v.PossibleReleaseDate >= c.DateFrom.Value),
                        "PossibleJoiningDate"=> query.Where(v => v.PossibleJoiningDate >= c.DateFrom.Value),
                        "RelieverJoiningDate"=> query.Where(v => v.RelieverJoiningDate >= c.DateFrom.Value),
                        _ => query
                    };
                }
                if (c.DateTo.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"                => query.Where(v => v.DOB              <= c.DateTo.Value),
                        "DateOfCommission"   => query.Where(v => v.DateOfCommission <= c.DateTo.Value),
                        "JoiningDate"        => query.Where(v => v.JoiningDate      <= c.DateTo.Value),
                        "RABServiceFrom"     => query.Where(v => v.RABServiceFrom   <= c.DateTo.Value),
                        "RABServiceTo"       => query.Where(v => v.RABServiceTo     <= c.DateTo.Value),
                        "PostingOrderDate"   => query.Where(v => v.PostingOrderDate <= c.DateTo.Value),
                        "PossibleReleaseDate"=> query.Where(v => v.PossibleReleaseDate <= c.DateTo.Value),
                        "PossibleJoiningDate"=> query.Where(v => v.PossibleJoiningDate <= c.DateTo.Value),
                        "RelieverJoiningDate"=> query.Where(v => v.RelieverJoiningDate <= c.DateTo.Value),
                        _ => query
                    };
                }
                return query;

            default:
                return query;
        }
    }

    // ══════════════════════════════════════════════════════════════════════
    //  Near-Home report (#10) — members posted within their serving unit's AOR
    //  district list for their OWN home district or their WIFE's present district.
    // ══════════════════════════════════════════════════════════════════════
    public async Task<DynamicEmployeeReportRepoResult> RunNearHomeAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default)
    {
        var requested = request.Columns is { Count: > 0 }
            ? request.Columns
            : NearHomeReportFieldRegistry.GetDefaultVisible().Select(f => f.FieldKey).ToList();
        var effectiveColumns = ExpandNearHomeColumns(requested);

        var query = _db.VwDynamicReportNearHome.AsNoTracking().AsQueryable();
        query = ApplyIdSearch(query, request.IdSearchText);

        // Inherently a "Servings" report; restricted callers are locked to
        // Servings, others may pass a status (defaults to Servings from the FE).
        var postingStatus = orgScopeRestricted ? "Servings" : request.PostingStatusFilter;
        if (!string.IsNullOrWhiteSpace(postingStatus))
        {
            if (postingStatus == "Supernumerary")
            {
                query = query.Where(v =>
                    v.PostingStatus == "Supernumerary"
                    || v.PostingStatus == "Pending"
                    || v.PostingStatus == "PendingForJoining");
            }
            else
            {
                query = query.Where(v => v.PostingStatus == postingStatus);
            }
        }

        if (allowedMemberTypeIds is { Count: > 0 })
        {
            var mtIds = allowedMemberTypeIds;
            query = query.Where(v => v.MemberTypeId.HasValue && mtIds.Contains(v.MemberTypeId.Value));
        }

        if (allowedEmployeeIds != null)
        {
            if (allowedEmployeeIds.Count == 0)
                query = query.Where(_ => false);
            else
                query = query.Where(v => allowedEmployeeIds.Contains(v.EmployeeID));
        }

        // Core report filter: serving unit's AOR contains the member's own home
        // district OR the wife's present district.
        query = query.Where(v => v.OwnDistrictMatch == true || v.SpouseDistrictMatch == true);

        if (request.Criteria != null)
        {
            foreach (var c in request.Criteria)
            {
                var def = NearHomeReportFieldRegistry.GetField(c.FieldKey);
                if (def == null || string.IsNullOrEmpty(def.EntityProperty)) continue;
                query = ApplyNearHomeCriterion(query, def, c);
            }
        }

        // Canonical order: Mother Org → Rank → Corps → Trade.
        var ordered = ApplyNearHomeOrder(query, request);

        var total = await query.CountAsync(cancellationToken);
        if (total == 0)
        {
            return new DynamicEmployeeReportRepoResult
            {
                Items = new List<Dictionary<string, object>>(),
                TotalCount = 0,
                Columns = requested,
            };
        }

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));

        var rows = await ordered.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);
        var items = rows.Select(r => ProjectNearHomeRow(r, effectiveColumns)).ToList();
        if (request.Columns != null
            && request.Columns.Contains("rmks", StringComparer.OrdinalIgnoreCase)
            && items.Count > 0)
        {
            await EnrichAdditionalRemarksAsync(items, cancellationToken);
        }
        return new DynamicEmployeeReportRepoResult
        {
            Items = items,
            TotalCount = total,
            Columns = requested,
        };
    }

    private static List<string> ExpandNearHomeColumns(IEnumerable<string> requested)
    {
        var result = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var key in requested)
        {
            var def = NearHomeReportFieldRegistry.GetField(key);
            if (def == null) continue;
            if (def.UnderlyingFields != null)
            {
                foreach (var u in def.UnderlyingFields)
                {
                    if (seen.Add(u)) result.Add(u);
                }
            }
            if (seen.Add(def.FieldKey)) result.Add(def.FieldKey);
        }
        return result;
    }

    private static readonly Dictionary<string, PropertyInfo> _nearHomePropCache =
        typeof(DynamicReportNearHomeView)
            .GetProperties()
            .ToDictionary(p => p.Name, StringComparer.Ordinal);

    private static Dictionary<string, object> ProjectNearHomeRow(
        DynamicReportNearHomeView row,
        List<string> columnKeys)
    {
        var result = new Dictionary<string, object>(columnKeys.Count + 2);
        result["employeeId"]   = row.EmployeeID;
        result["memberTypeId"] = row.MemberTypeId;
        foreach (var key in columnKeys)
        {
            var def = NearHomeReportFieldRegistry.GetField(key);
            if (def == null) continue;
            var displayProp = def.DisplayProperty ?? def.EntityProperty;
            if (string.IsNullOrEmpty(displayProp)) continue;
            if (_nearHomePropCache.TryGetValue(displayProp, out var prop))
                result[key] = prop.GetValue(row);
            if (!string.IsNullOrEmpty(def.DisplayPropertyBN)
                && _nearHomePropCache.TryGetValue(def.DisplayPropertyBN, out var propBN))
            {
                result[key + "BN"] = propBN.GetValue(row);
            }
        }
        return result;
    }

    // Instance (not static) — the rabRankEquivalent sentinel needs _db to
    // EXISTS against RankEquivalent. Shared by the Near-Home and Rank-Wise
    // reports (same view, same EntityProperty names).
    private IQueryable<DynamicReportNearHomeView> ApplyNearHomeCriterion(
        IQueryable<DynamicReportNearHomeView> query,
        ReportFieldDefinition def,
        DynamicSearchCriterion c)
    {
        var prop = def.EntityProperty;
        switch (def.FieldType)
        {
            case ReportFieldType.Text when !string.IsNullOrWhiteSpace(c.TextValue):
                return prop switch
                {
                    "RABID"         => query.Where(v => v.RABID == c.TextValue),
                    "ServiceId"     => query.Where(v => v.ServiceId == c.TextValue),
                    "NID"           => query.Where(v => v.NID == c.TextValue || v.NIDOld == c.TextValue),
                    "NameEnglish"   => query.Where(v => v.NameEnglish != null && v.NameEnglish.Contains(c.TextValue)),
                    "NameBangla"    => query.Where(v => v.NameBangla != null && v.NameBangla.Contains(c.TextValue)),
                    "MobileNo"      => query.Where(v => v.MobileNo != null && v.MobileNo.Contains(c.TextValue)),
                    "Email"         => query.Where(v => v.Email != null && v.Email.Contains(c.TextValue)),
                    "BloodGroup"    => query.Where(v => v.BloodGroup != null && v.BloodGroup.Trim() == c.TextValue.Trim()),
                    "TradeRemarks"  => query.Where(v => v.TradeRemarks != null && v.TradeRemarks.Contains(c.TextValue)),
                    "PostingStatus" => query.Where(v => v.PostingStatus == c.TextValue),
                    "RABUnit"       => query.Where(v => v.RABUnit != null && v.RABUnit.Contains(c.TextValue)),
                    _ => query
                };

            case ReportFieldType.ExactId when c.IdValues != null && c.IdValues.Count > 0:
            {
                var ids = c.IdValues;
                return prop switch
                {
                    "CorpsId"              => query.Where(v => v.CorpsId != null && ids.Contains(v.CorpsId.Value)),
                    "TradeId"              => query.Where(v => v.TradeId != null && ids.Contains(v.TradeId.Value)),
                    "MotherOrganizationId" => query.Where(v => v.MotherOrganizationId != null && ids.Contains(v.MotherOrganizationId.Value)),
                    "ArmyRankId"           => query.Where(v => v.ArmyRankId != null && ids.Contains(v.ArmyRankId.Value)),
                    "AppointmentId"        => query.Where(v => v.AppointmentId != null && ids.Contains(v.AppointmentId.Value)),
                    "MemberTypeId"         => query.Where(v => v.MemberTypeId != null && ids.Contains(v.MemberTypeId.Value)),
                    "MotherUnitId"         => query.Where(v => v.MotherUnitId != null && ids.Contains(v.MotherUnitId.Value)),
                    "RABUnitId"            => query.Where(v => v.RABUnitId != null && ids.Contains(v.RABUnitId.Value)),
                    "RABOrgNodeAny"         => query.Where(v => (v.RABUnitId != null && ids.Contains(v.RABUnitId.Value)) || (v.RABWingId != null && ids.Contains(v.RABWingId.Value)) || (v.RABBranchId != null && ids.Contains(v.RABBranchId.Value)) || (v.RABSubBranchId != null && ids.Contains(v.RABSubBranchId.Value)) || (v.RABSectionId != null && ids.Contains(v.RABSectionId.Value)) || (v.RABSubSectionId != null && ids.Contains(v.RABSubSectionId.Value))),
                    "OfficerTypeId"        => query.Where(v => v.OfficerTypeId != null && ids.Contains(v.OfficerTypeId.Value)),
                    // "Employee's ArmyRank is equivalent to ANY of the picked
                    // RAB rank tiers" — EXISTS against RankEquivalent.
                    "RabRankEquivalentMatchId" => query.Where(v =>
                        v.ArmyRankId != null
                        && _db.RankEquivalent.Any(r =>
                            ids.Contains(r.EquivalentNameID)
                            && r.MotherOrgRankId == v.ArmyRankId.Value)),
                    _ => query
                };
            }

            case ReportFieldType.ExactId when c.IdValue.HasValue && c.IdValue.Value > 0:
                return prop switch
                {
                    "PrefixId"             => query.Where(v => v.PrefixId == c.IdValue.Value),
                    "AppointmentId"        => query.Where(v => v.AppointmentId == c.IdValue.Value),
                    "MemberTypeId"         => query.Where(v => v.MemberTypeId == c.IdValue.Value),
                    "MotherOrganizationId" => query.Where(v => v.MotherOrganizationId == c.IdValue.Value),
                    "ArmyRankId"           => query.Where(v => v.ArmyRankId == c.IdValue.Value),
                    "CorpsId"              => query.Where(v => v.CorpsId == c.IdValue.Value),
                    "TradeId"              => query.Where(v => v.TradeId == c.IdValue.Value),
                    "GenderId"             => query.Where(v => v.GenderId == c.IdValue.Value),
                    "MotherUnitId"         => query.Where(v => v.MotherUnitId == c.IdValue.Value),
                    "RABUnitId"            => query.Where(v => v.RABUnitId == c.IdValue.Value),
                    "RABOrgNodeAny"         => query.Where(v => v.RABUnitId == c.IdValue.Value || v.RABWingId == c.IdValue.Value || v.RABBranchId == c.IdValue.Value || v.RABSubBranchId == c.IdValue.Value || v.RABSectionId == c.IdValue.Value || v.RABSubSectionId == c.IdValue.Value),
                    "ReligionId"           => query.Where(v => v.ReligionId == c.IdValue.Value),
                    "MaritalStatusId"      => query.Where(v => v.MaritalStatusId == c.IdValue.Value),
                    "OfficerTypeId"        => query.Where(v => v.OfficerTypeId == c.IdValue.Value),
                    // Single-tier form of the multi-value case above.
                    "RabRankEquivalentMatchId" => query.Where(v =>
                        v.ArmyRankId != null
                        && _db.RankEquivalent.Any(r =>
                            r.EquivalentNameID == c.IdValue.Value
                            && r.MotherOrgRankId == v.ArmyRankId.Value)),
                    _ => query
                };

            case ReportFieldType.DateRange:
                if (c.DateFrom.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"              => query.Where(v => v.DOB              >= c.DateFrom.Value),
                        "DateOfCommission" => query.Where(v => v.DateOfCommission >= c.DateFrom.Value),
                        "JoiningDate"      => query.Where(v => v.JoiningDate      >= c.DateFrom.Value),
                        "RABServiceFrom"   => query.Where(v => v.RABServiceFrom   >= c.DateFrom.Value),
                        "RABServiceTo"     => query.Where(v => v.RABServiceTo     >= c.DateFrom.Value),
                        "CurrentUnitFrom"  => query.Where(v => v.CurrentUnitFrom  >= c.DateFrom.Value),
                        _ => query
                    };
                }
                if (c.DateTo.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"              => query.Where(v => v.DOB              <= c.DateTo.Value),
                        "DateOfCommission" => query.Where(v => v.DateOfCommission <= c.DateTo.Value),
                        "JoiningDate"      => query.Where(v => v.JoiningDate      <= c.DateTo.Value),
                        "RABServiceFrom"   => query.Where(v => v.RABServiceFrom   <= c.DateTo.Value),
                        "RABServiceTo"     => query.Where(v => v.RABServiceTo     <= c.DateTo.Value),
                        "CurrentUnitFrom"  => query.Where(v => v.CurrentUnitFrom  <= c.DateTo.Value),
                        _ => query
                    };
                }
                return query;

            default:
                return query;
        }
    }

    // ══════════════════════════════════════════════════════════════════════
    //  Rank-wise report — reuses vw_DynamicReportNearHome (no AOR filter).
    //  Frontend requires a single Mother Org + Rank (passed as criteria).
    // ══════════════════════════════════════════════════════════════════════
    public async Task<DynamicEmployeeReportRepoResult> RunRankWiseAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default)
    {
        var requested = request.Columns is { Count: > 0 }
            ? request.Columns
            : RankWiseReportFieldRegistry.GetDefaultVisible().Select(f => f.FieldKey).ToList();

        // Expand composites using the rank-wise registry.
        var effectiveColumns = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var key in requested)
        {
            var def = RankWiseReportFieldRegistry.GetField(key);
            if (def == null) continue;
            if (def.UnderlyingFields != null)
                foreach (var u in def.UnderlyingFields)
                    if (seen.Add(u)) effectiveColumns.Add(u);
            if (seen.Add(def.FieldKey)) effectiveColumns.Add(def.FieldKey);
        }

        var query = _db.VwDynamicReportNearHome.AsNoTracking().AsQueryable();
        query = ApplyIdSearch(query, request.IdSearchText);

        // Rank-wise report is presently-serving only (hard-forced).
        query = query.Where(v => v.PostingStatus == "Servings");

        if (allowedMemberTypeIds is { Count: > 0 })
        {
            var mtIds = allowedMemberTypeIds;
            query = query.Where(v => v.MemberTypeId.HasValue && mtIds.Contains(v.MemberTypeId.Value));
        }

        if (allowedEmployeeIds != null)
        {
            if (allowedEmployeeIds.Count == 0)
                query = query.Where(_ => false);
            else
                query = query.Where(v => allowedEmployeeIds.Contains(v.EmployeeID));
        }

        // NOTE: no AOR match filter (unlike RunNearHomeAsync).
        if (request.Criteria != null)
        {
            foreach (var c in request.Criteria)
            {
                var def = RankWiseReportFieldRegistry.GetField(c.FieldKey);
                if (def == null || string.IsNullOrEmpty(def.EntityProperty)) continue;
                query = ApplyNearHomeCriterion(query, def, c);
            }
        }

        // Canonical order: Mother Org → Rank → Corps → Trade.
        var ordered = ApplyRankWiseOrder(query, request);

        var total = await query.CountAsync(cancellationToken);
        if (total == 0)
        {
            return new DynamicEmployeeReportRepoResult
            {
                Items = new List<Dictionary<string, object>>(),
                TotalCount = 0,
                Columns = requested,
            };
        }

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));

        var rows = await ordered.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);
        var items = rows.Select(r => ProjectRankWiseRow(r, effectiveColumns)).ToList();
        if (request.Columns != null
            && request.Columns.Contains("rmks", StringComparer.OrdinalIgnoreCase)
            && items.Count > 0)
        {
            await EnrichAdditionalRemarksAsync(items, cancellationToken);
        }
        // Use the member-type report's combined EN/BN remarks when requested.
        if (requested.Contains("allRemarks", StringComparer.OrdinalIgnoreCase)
            && items.Count > 0)
        {
            await EnrichAllRemarksAsync(items, cancellationToken);
        }
        return new DynamicEmployeeReportRepoResult
        {
            Items = items,
            TotalCount = total,
            Columns = requested,
        };
    }

    private static Dictionary<string, object> ProjectRankWiseRow(
        DynamicReportNearHomeView row,
        List<string> columnKeys)
    {
        var result = new Dictionary<string, object>(columnKeys.Count + 2);
        result["employeeId"]   = row.EmployeeID;
        result["memberTypeId"] = row.MemberTypeId;
        foreach (var key in columnKeys)
        {
            var def = RankWiseReportFieldRegistry.GetField(key);
            if (def == null) continue;
            var displayProp = def.DisplayProperty ?? def.EntityProperty;
            if (string.IsNullOrEmpty(displayProp)) continue;
            if (_nearHomePropCache.TryGetValue(displayProp, out var prop))
                result[key] = prop.GetValue(row);
            if (!string.IsNullOrEmpty(def.DisplayPropertyBN)
                && _nearHomePropCache.TryGetValue(def.DisplayPropertyBN, out var propBN))
            {
                result[key + "BN"] = propBN.GetValue(row);
            }
        }
        return result;
    }

    // ══════════════════════════════════════════════════════════════════════
    //  Joining-Leave report (#15) — IsJoiningLeave movements exploded per member.
    // ══════════════════════════════════════════════════════════════════════
    public async Task<DynamicEmployeeReportRepoResult> RunJoiningLeaveAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default)
    {
        var requested = request.Columns is { Count: > 0 }
            ? request.Columns
            : JoiningLeaveReportFieldRegistry.GetDefaultVisible().Select(f => f.FieldKey).ToList();
        var effectiveColumns = ExpandJoiningLeaveColumns(requested);

        var query = _db.VwDynamicReportJoiningLeave.AsNoTracking().AsQueryable();
        query = ApplyIdSearch(query, request.IdSearchText);

        // These are serving members; restricted callers are locked to Servings.
        var postingStatus = orgScopeRestricted ? "Servings" : request.PostingStatusFilter;
        if (!string.IsNullOrWhiteSpace(postingStatus))
        {
            if (postingStatus == "Supernumerary")
            {
                query = query.Where(v =>
                    v.PostingStatus == "Supernumerary"
                    || v.PostingStatus == "Pending"
                    || v.PostingStatus == "PendingForJoining");
            }
            else
            {
                query = query.Where(v => v.PostingStatus == postingStatus);
            }
        }

        if (allowedMemberTypeIds is { Count: > 0 })
        {
            var mtIds = allowedMemberTypeIds;
            query = query.Where(v => v.MemberTypeId.HasValue && mtIds.Contains(v.MemberTypeId.Value));
        }

        if (allowedEmployeeIds != null)
        {
            if (allowedEmployeeIds.Count == 0)
                query = query.Where(_ => false);
            else
                query = query.Where(v => allowedEmployeeIds.Contains(v.EmployeeID));
        }

        // Leave-window filter. With an explicit From/To, keep movements whose
        // leave window OVERLAPS [from, to]. With neither, default to members
        // CURRENTLY on joining leave (today within the window).
        var hasFrom = DateOnly.TryParse(request.JoiningLeaveDateFrom, out var jlFrom);
        var hasTo = DateOnly.TryParse(request.JoiningLeaveDateTo, out var jlTo);
        if (hasFrom || hasTo)
        {
            if (hasFrom)
                query = query.Where(v => v.JoiningLeaveTo == null || v.JoiningLeaveTo >= jlFrom);
            if (hasTo)
                query = query.Where(v => v.JoiningLeaveFrom == null || v.JoiningLeaveFrom <= jlTo);
        }
        else
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            query = query.Where(v =>
                (v.JoiningLeaveFrom == null || v.JoiningLeaveFrom <= today)
                && (v.JoiningLeaveTo == null || v.JoiningLeaveTo >= today));
        }

        if (request.Criteria != null)
        {
            foreach (var c in request.Criteria)
            {
                var def = JoiningLeaveReportFieldRegistry.GetField(c.FieldKey);
                if (def == null || string.IsNullOrEmpty(def.EntityProperty)) continue;
                query = ApplyJoiningLeaveCriterion(query, def, c);
            }
        }

        // Canonical order: Mother Org → Rank → Corps → Trade, then leave date.
        var ordered = ApplyJoiningLeaveOrder(query, request);

        var total = await query.CountAsync(cancellationToken);
        if (total == 0)
        {
            return new DynamicEmployeeReportRepoResult
            {
                Items = new List<Dictionary<string, object>>(),
                TotalCount = 0,
                Columns = requested,
            };
        }

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));

        var rows = await ordered.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);
        var items = rows.Select(r => ProjectJoiningLeaveRow(r, effectiveColumns)).ToList();
        return new DynamicEmployeeReportRepoResult
        {
            Items = items,
            TotalCount = total,
            Columns = requested,
        };
    }

    private static List<string> ExpandJoiningLeaveColumns(IEnumerable<string> requested)
    {
        var result = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var key in requested)
        {
            var def = JoiningLeaveReportFieldRegistry.GetField(key);
            if (def == null) continue;
            if (def.UnderlyingFields != null)
            {
                foreach (var u in def.UnderlyingFields)
                {
                    if (seen.Add(u)) result.Add(u);
                }
            }
            if (seen.Add(def.FieldKey)) result.Add(def.FieldKey);
        }
        return result;
    }

    private static readonly Dictionary<string, PropertyInfo> _joiningLeavePropCache =
        typeof(DynamicReportJoiningLeaveView)
            .GetProperties()
            .ToDictionary(p => p.Name, StringComparer.Ordinal);

    private static Dictionary<string, object> ProjectJoiningLeaveRow(
        DynamicReportJoiningLeaveView row,
        List<string> columnKeys)
    {
        var result = new Dictionary<string, object>(columnKeys.Count + 3);
        result["employeeId"]   = row.EmployeeID;
        result["memberTypeId"] = row.MemberTypeId;
        result["rmks"]         = row.MovementRemarks;
        foreach (var key in columnKeys)
        {
            var def = JoiningLeaveReportFieldRegistry.GetField(key);
            if (def == null) continue;
            var displayProp = def.DisplayProperty ?? def.EntityProperty;
            if (string.IsNullOrEmpty(displayProp)) continue;
            if (_joiningLeavePropCache.TryGetValue(displayProp, out var prop))
                result[key] = prop.GetValue(row);
            if (!string.IsNullOrEmpty(def.DisplayPropertyBN)
                && _joiningLeavePropCache.TryGetValue(def.DisplayPropertyBN, out var propBN))
            {
                result[key + "BN"] = propBN.GetValue(row);
            }
        }
        return result;
    }

    private static IQueryable<DynamicReportJoiningLeaveView> ApplyJoiningLeaveCriterion(
        IQueryable<DynamicReportJoiningLeaveView> query,
        ReportFieldDefinition def,
        DynamicSearchCriterion c)
    {
        var prop = def.EntityProperty;
        switch (def.FieldType)
        {
            case ReportFieldType.Text when !string.IsNullOrWhiteSpace(c.TextValue):
                return prop switch
                {
                    "RABID"         => query.Where(v => v.RABID == c.TextValue),
                    "ServiceId"     => query.Where(v => v.ServiceId == c.TextValue),
                    "NID"           => query.Where(v => v.NID == c.TextValue || v.NIDOld == c.TextValue),
                    "NameEnglish"   => query.Where(v => v.NameEnglish != null && v.NameEnglish.Contains(c.TextValue)),
                    "NameBangla"    => query.Where(v => v.NameBangla != null && v.NameBangla.Contains(c.TextValue)),
                    "MobileNo"      => query.Where(v => v.MobileNo != null && v.MobileNo.Contains(c.TextValue)),
                    "Email"         => query.Where(v => v.Email != null && v.Email.Contains(c.TextValue)),
                    "BloodGroup"    => query.Where(v => v.BloodGroup != null && v.BloodGroup.Trim() == c.TextValue.Trim()),
                    "PostingStatus" => query.Where(v => v.PostingStatus == c.TextValue),
                    "PresentBnWg"   => query.Where(v => v.PresentBnWg != null && v.PresentBnWg.Contains(c.TextValue)),
                    "PostedBnWg"    => query.Where(v => v.PostedBnWg != null && v.PostedBnWg.Contains(c.TextValue)),
                    _ => query
                };

            case ReportFieldType.ExactId when c.IdValues != null && c.IdValues.Count > 0:
            {
                var ids = c.IdValues;
                return prop switch
                {
                    "CorpsId"              => query.Where(v => v.CorpsId != null && ids.Contains(v.CorpsId.Value)),
                    "TradeId"              => query.Where(v => v.TradeId != null && ids.Contains(v.TradeId.Value)),
                    "MotherOrganizationId" => query.Where(v => v.MotherOrganizationId != null && ids.Contains(v.MotherOrganizationId.Value)),
                    "ArmyRankId"           => query.Where(v => v.ArmyRankId != null && ids.Contains(v.ArmyRankId.Value)),
                    "AppointmentId"        => query.Where(v => v.AppointmentId != null && ids.Contains(v.AppointmentId.Value)),
                    "MemberTypeId"         => query.Where(v => v.MemberTypeId != null && ids.Contains(v.MemberTypeId.Value)),
                    "MotherUnitId"         => query.Where(v => v.MotherUnitId != null && ids.Contains(v.MotherUnitId.Value)),
                    "RABUnitId"            => query.Where(v => v.RABUnitId != null && ids.Contains(v.RABUnitId.Value)),
                    "RABOrgNodeAny"         => query.Where(v => (v.RABUnitId != null && ids.Contains(v.RABUnitId.Value)) || (v.RABWingId != null && ids.Contains(v.RABWingId.Value)) || (v.RABBranchId != null && ids.Contains(v.RABBranchId.Value)) || (v.RABSubBranchId != null && ids.Contains(v.RABSubBranchId.Value)) || (v.RABSectionId != null && ids.Contains(v.RABSectionId.Value)) || (v.RABSubSectionId != null && ids.Contains(v.RABSubSectionId.Value))),
                    "OfficerTypeId"        => query.Where(v => v.OfficerTypeId != null && ids.Contains(v.OfficerTypeId.Value)),
                    _ => query
                };
            }

            case ReportFieldType.ExactId when c.IdValue.HasValue && c.IdValue.Value > 0:
                return prop switch
                {
                    "PrefixId"             => query.Where(v => v.PrefixId == c.IdValue.Value),
                    "AppointmentId"        => query.Where(v => v.AppointmentId == c.IdValue.Value),
                    "MemberTypeId"         => query.Where(v => v.MemberTypeId == c.IdValue.Value),
                    "MotherOrganizationId" => query.Where(v => v.MotherOrganizationId == c.IdValue.Value),
                    "ArmyRankId"           => query.Where(v => v.ArmyRankId == c.IdValue.Value),
                    "CorpsId"              => query.Where(v => v.CorpsId == c.IdValue.Value),
                    "TradeId"              => query.Where(v => v.TradeId == c.IdValue.Value),
                    "GenderId"             => query.Where(v => v.GenderId == c.IdValue.Value),
                    "MotherUnitId"         => query.Where(v => v.MotherUnitId == c.IdValue.Value),
                    "RABUnitId"            => query.Where(v => v.RABUnitId == c.IdValue.Value),
                    "RABOrgNodeAny"         => query.Where(v => v.RABUnitId == c.IdValue.Value || v.RABWingId == c.IdValue.Value || v.RABBranchId == c.IdValue.Value || v.RABSubBranchId == c.IdValue.Value || v.RABSectionId == c.IdValue.Value || v.RABSubSectionId == c.IdValue.Value),
                    "ReligionId"           => query.Where(v => v.ReligionId == c.IdValue.Value),
                    "MaritalStatusId"      => query.Where(v => v.MaritalStatusId == c.IdValue.Value),
                    "OfficerTypeId"        => query.Where(v => v.OfficerTypeId == c.IdValue.Value),
                    _ => query
                };

            case ReportFieldType.DateRange:
                if (c.DateFrom.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"              => query.Where(v => v.DOB              >= c.DateFrom.Value),
                        "DateOfCommission" => query.Where(v => v.DateOfCommission >= c.DateFrom.Value),
                        "JoiningDate"      => query.Where(v => v.JoiningDate      >= c.DateFrom.Value),
                        "JoiningLeaveTo"   => query.Where(v => v.JoiningLeaveTo   >= c.DateFrom.Value),
                        "JoiningLeaveFrom" => query.Where(v => v.JoiningLeaveFrom >= c.DateFrom.Value),
                        _ => query
                    };
                }
                if (c.DateTo.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"              => query.Where(v => v.DOB              <= c.DateTo.Value),
                        "DateOfCommission" => query.Where(v => v.DateOfCommission <= c.DateTo.Value),
                        "JoiningDate"      => query.Where(v => v.JoiningDate      <= c.DateTo.Value),
                        "JoiningLeaveTo"   => query.Where(v => v.JoiningLeaveTo   <= c.DateTo.Value),
                        "JoiningLeaveFrom" => query.Where(v => v.JoiningLeaveFrom <= c.DateTo.Value),
                        _ => query
                    };
                }
                return query;

            default:
                return query;
        }
    }

    // ══════════════════════════════════════════════════════════════════════
    //  Movement report ("Members on Movement") — one row per (movement ×
    //  member); defaults to members NOT yet returned (currently on movement).
    // ══════════════════════════════════════════════════════════════════════
    public async Task<DynamicEmployeeReportRepoResult> RunMovementAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default)
    {
        var requested = request.Columns is { Count: > 0 }
            ? request.Columns
            : MovementReportFieldRegistry.GetDefaultVisible().Select(f => f.FieldKey).ToList();
        var effectiveColumns = ExpandMovementColumns(requested);

        var query = _db.VwDynamicReportMovement.AsNoTracking().AsQueryable();
        query = ApplyIdSearch(query, request.IdSearchText);

        // These are serving members; restricted callers are locked to Servings.
        var postingStatus = orgScopeRestricted ? "Servings" : request.PostingStatusFilter;
        if (!string.IsNullOrWhiteSpace(postingStatus))
        {
            if (postingStatus == "Supernumerary")
            {
                query = query.Where(v =>
                    v.PostingStatus == "Supernumerary"
                    || v.PostingStatus == "Pending"
                    || v.PostingStatus == "PendingForJoining");
            }
            else
            {
                query = query.Where(v => v.PostingStatus == postingStatus);
            }
        }

        if (allowedMemberTypeIds is { Count: > 0 })
        {
            var mtIds = allowedMemberTypeIds;
            query = query.Where(v => v.MemberTypeId.HasValue && mtIds.Contains(v.MemberTypeId.Value));
        }

        if (allowedEmployeeIds != null)
        {
            if (allowedEmployeeIds.Count == 0)
                query = query.Where(_ => false);
            else
                query = query.Where(v => allowedEmployeeIds.Contains(v.EmployeeID));
        }

        // ── Movement-specific filters (dedicated request slots) ────────────
        if (request.MovementType.HasValue)
            query = query.Where(v => v.MovementTypeId == request.MovementType.Value);
        if (request.MoveOrderType.HasValue)
            query = query.Where(v => v.MoveOrderTypeId == request.MoveOrderType.Value);
        if (request.MovementReasonId.HasValue && request.MovementReasonId.Value > 0)
            query = query.Where(v => v.MovementReasonId == request.MovementReasonId.Value);
        if (request.DestinedRABUnitId.HasValue && request.DestinedRABUnitId.Value > 0)
            query = query.Where(v => v.DestinedRABUnitId == request.DestinedRABUnitId.Value);

        // Returned-state. Default (null/empty/"NotReturned") = currently on
        // movement (IsReturned = false). "Returned" = returned. "All" = both.
        var returned = (request.MovementReturnedFilter ?? string.Empty).Trim();
        if (returned.Equals("Returned", StringComparison.OrdinalIgnoreCase))
            query = query.Where(v => v.IsReturned);
        else if (!returned.Equals("All", StringComparison.OrdinalIgnoreCase))
            query = query.Where(v => !v.IsReturned);

        // DateOfRelease window — keep movements released within [from, to].
        if (DateOnly.TryParse(request.MovementDateFrom, out var mvFrom))
            query = query.Where(v => v.DateOfRelease != null && v.DateOfRelease >= mvFrom);
        if (DateOnly.TryParse(request.MovementDateTo, out var mvTo))
            query = query.Where(v => v.DateOfRelease != null && v.DateOfRelease <= mvTo);

        if (request.Criteria != null)
        {
            foreach (var c in request.Criteria)
            {
                var def = MovementReportFieldRegistry.GetField(c.FieldKey);
                if (def == null || string.IsNullOrEmpty(def.EntityProperty)) continue;
                query = ApplyMovementCriterion(query, def, c);
            }
        }

        // Canonical order: Mother Org → Rank → Corps → Trade, then release date.
        var ordered = ApplyMovementOrder(query, request);

        var total = await query.CountAsync(cancellationToken);
        if (total == 0)
        {
            return new DynamicEmployeeReportRepoResult
            {
                Items = new List<Dictionary<string, object>>(),
                TotalCount = 0,
                Columns = requested,
            };
        }

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));

        var rows = await ordered.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);
        var items = rows.Select(r => ProjectMovementRow(r, effectiveColumns)).ToList();
        return new DynamicEmployeeReportRepoResult
        {
            Items = items,
            TotalCount = total,
            Columns = requested,
        };
    }

    private static List<string> ExpandMovementColumns(IEnumerable<string> requested)
    {
        var result = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var key in requested)
        {
            var def = MovementReportFieldRegistry.GetField(key);
            if (def == null) continue;
            if (def.UnderlyingFields != null)
            {
                foreach (var u in def.UnderlyingFields)
                {
                    if (seen.Add(u)) result.Add(u);
                }
            }
            if (seen.Add(def.FieldKey)) result.Add(def.FieldKey);
        }
        return result;
    }

    private static readonly Dictionary<string, PropertyInfo> _movementPropCache =
        typeof(DynamicReportMovementView)
            .GetProperties()
            .ToDictionary(p => p.Name, StringComparer.Ordinal);

    private static Dictionary<string, object> ProjectMovementRow(
        DynamicReportMovementView row,
        List<string> columnKeys)
    {
        var result = new Dictionary<string, object>(columnKeys.Count + 3);
        result["employeeId"]   = row.EmployeeID;
        result["memberTypeId"] = row.MemberTypeId;
        result["rmks"]         = row.MovementRemarks;
        foreach (var key in columnKeys)
        {
            var def = MovementReportFieldRegistry.GetField(key);
            if (def == null) continue;
            var displayProp = def.DisplayProperty ?? def.EntityProperty;
            if (string.IsNullOrEmpty(displayProp)) continue;
            if (_movementPropCache.TryGetValue(displayProp, out var prop))
                result[key] = prop.GetValue(row);
            if (!string.IsNullOrEmpty(def.DisplayPropertyBN)
                && _movementPropCache.TryGetValue(def.DisplayPropertyBN, out var propBN))
            {
                result[key + "BN"] = propBN.GetValue(row);
            }
        }
        return result;
    }

    // Instance (not static) — the rabRankEquivalent sentinel needs _db to
    // EXISTS against RankEquivalent.
    private IQueryable<DynamicReportMovementView> ApplyMovementCriterion(
        IQueryable<DynamicReportMovementView> query,
        ReportFieldDefinition def,
        DynamicSearchCriterion c)
    {
        var prop = def.EntityProperty;
        switch (def.FieldType)
        {
            case ReportFieldType.Text when !string.IsNullOrWhiteSpace(c.TextValue):
                return prop switch
                {
                    "RABID"          => query.Where(v => v.RABID == c.TextValue),
                    "ServiceId"      => query.Where(v => v.ServiceId == c.TextValue),
                    "NID"            => query.Where(v => v.NID == c.TextValue || v.NIDOld == c.TextValue),
                    "NameEnglish"    => query.Where(v => v.NameEnglish != null && v.NameEnglish.Contains(c.TextValue)),
                    "NameBangla"     => query.Where(v => v.NameBangla != null && v.NameBangla.Contains(c.TextValue)),
                    "MobileNo"       => query.Where(v => v.MobileNo != null && v.MobileNo.Contains(c.TextValue)),
                    "Email"          => query.Where(v => v.Email != null && v.Email.Contains(c.TextValue)),
                    "BloodGroup"     => query.Where(v => v.BloodGroup != null && v.BloodGroup.Trim() == c.TextValue.Trim()),
                    "PostingStatus"  => query.Where(v => v.PostingStatus == c.TextValue),
                    "CurrentUnit"    => query.Where(v => v.CurrentUnit != null && v.CurrentUnit.Contains(c.TextValue)),
                    "DestinedUnit"   => query.Where(v => v.DestinedUnit != null && v.DestinedUnit.Contains(c.TextValue)),
                    _ => query
                };

            case ReportFieldType.ExactId when c.IdValues != null && c.IdValues.Count > 0:
            {
                var ids = c.IdValues;
                return prop switch
                {
                    "CorpsId"              => query.Where(v => v.CorpsId != null && ids.Contains(v.CorpsId.Value)),
                    "TradeId"              => query.Where(v => v.TradeId != null && ids.Contains(v.TradeId.Value)),
                    "MotherOrganizationId" => query.Where(v => v.MotherOrganizationId != null && ids.Contains(v.MotherOrganizationId.Value)),
                    "ArmyRankId"           => query.Where(v => v.ArmyRankId != null && ids.Contains(v.ArmyRankId.Value)),
                    "AppointmentId"        => query.Where(v => v.AppointmentId != null && ids.Contains(v.AppointmentId.Value)),
                    "MemberTypeId"         => query.Where(v => v.MemberTypeId != null && ids.Contains(v.MemberTypeId.Value)),
                    "MotherUnitId"         => query.Where(v => v.MotherUnitId != null && ids.Contains(v.MotherUnitId.Value)),
                    "RABUnitId"            => query.Where(v => v.RABUnitId != null && ids.Contains(v.RABUnitId.Value)),
                    "RABOrgNodeAny"         => query.Where(v => (v.RABUnitId != null && ids.Contains(v.RABUnitId.Value)) || (v.RABWingId != null && ids.Contains(v.RABWingId.Value)) || (v.RABBranchId != null && ids.Contains(v.RABBranchId.Value)) || (v.RABSubBranchId != null && ids.Contains(v.RABSubBranchId.Value)) || (v.RABSectionId != null && ids.Contains(v.RABSectionId.Value)) || (v.RABSubSectionId != null && ids.Contains(v.RABSubSectionId.Value))),
                    "OfficerTypeId"        => query.Where(v => v.OfficerTypeId != null && ids.Contains(v.OfficerTypeId.Value)),
                    // "Employee's ArmyRank is equivalent to ANY of the picked
                    // RAB rank tiers" — EXISTS against RankEquivalent.
                    "RabRankEquivalentMatchId" => query.Where(v =>
                        v.ArmyRankId != null
                        && _db.RankEquivalent.Any(r =>
                            ids.Contains(r.EquivalentNameID)
                            && r.MotherOrgRankId == v.ArmyRankId.Value)),
                    _ => query
                };
            }

            case ReportFieldType.ExactId when c.IdValue.HasValue && c.IdValue.Value > 0:
                return prop switch
                {
                    "PrefixId"             => query.Where(v => v.PrefixId == c.IdValue.Value),
                    "AppointmentId"        => query.Where(v => v.AppointmentId == c.IdValue.Value),
                    "MemberTypeId"         => query.Where(v => v.MemberTypeId == c.IdValue.Value),
                    "MotherOrganizationId" => query.Where(v => v.MotherOrganizationId == c.IdValue.Value),
                    "ArmyRankId"           => query.Where(v => v.ArmyRankId == c.IdValue.Value),
                    "CorpsId"              => query.Where(v => v.CorpsId == c.IdValue.Value),
                    "TradeId"              => query.Where(v => v.TradeId == c.IdValue.Value),
                    "GenderId"             => query.Where(v => v.GenderId == c.IdValue.Value),
                    "MotherUnitId"         => query.Where(v => v.MotherUnitId == c.IdValue.Value),
                    "RABUnitId"            => query.Where(v => v.RABUnitId == c.IdValue.Value),
                    "RABOrgNodeAny"         => query.Where(v => v.RABUnitId == c.IdValue.Value || v.RABWingId == c.IdValue.Value || v.RABBranchId == c.IdValue.Value || v.RABSubBranchId == c.IdValue.Value || v.RABSectionId == c.IdValue.Value || v.RABSubSectionId == c.IdValue.Value),
                    "ReligionId"           => query.Where(v => v.ReligionId == c.IdValue.Value),
                    "MaritalStatusId"      => query.Where(v => v.MaritalStatusId == c.IdValue.Value),
                    "OfficerTypeId"        => query.Where(v => v.OfficerTypeId == c.IdValue.Value),
                    // Single-tier form of the multi-value case above.
                    "RabRankEquivalentMatchId" => query.Where(v =>
                        v.ArmyRankId != null
                        && _db.RankEquivalent.Any(r =>
                            r.EquivalentNameID == c.IdValue.Value
                            && r.MotherOrgRankId == v.ArmyRankId.Value)),
                    _ => query
                };

            case ReportFieldType.DateRange:
                if (c.DateFrom.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"              => query.Where(v => v.DOB              >= c.DateFrom.Value),
                        "DateOfCommission" => query.Where(v => v.DateOfCommission >= c.DateFrom.Value),
                        "JoiningDate"      => query.Where(v => v.JoiningDate      >= c.DateFrom.Value),
                        "DateOfRelease"    => query.Where(v => v.DateOfRelease    >= c.DateFrom.Value),
                        "DateOfReduce"     => query.Where(v => v.DateOfReduce     >= c.DateFrom.Value),
                        "TakeoverDate"     => query.Where(v => v.TakeoverDate     >= c.DateFrom.Value),
                        "HandoverDate"     => query.Where(v => v.HandoverDate     >= c.DateFrom.Value),
                        "ReturnDate"       => query.Where(v => v.ReturnDate       >= c.DateFrom.Value),
                        _ => query
                    };
                }
                if (c.DateTo.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"              => query.Where(v => v.DOB              <= c.DateTo.Value),
                        "DateOfCommission" => query.Where(v => v.DateOfCommission <= c.DateTo.Value),
                        "JoiningDate"      => query.Where(v => v.JoiningDate      <= c.DateTo.Value),
                        "DateOfRelease"    => query.Where(v => v.DateOfRelease    <= c.DateTo.Value),
                        "DateOfReduce"     => query.Where(v => v.DateOfReduce     <= c.DateTo.Value),
                        "TakeoverDate"     => query.Where(v => v.TakeoverDate     <= c.DateTo.Value),
                        "HandoverDate"     => query.Where(v => v.HandoverDate     <= c.DateTo.Value),
                        "ReturnDate"       => query.Where(v => v.ReturnDate       <= c.DateTo.Value),
                        _ => query
                    };
                }
                return query;

            default:
                return query;
        }
    }

    // ══════════════════════════════════════════════════════════════════════
    //  Leave report (leave-application / history) — one row per approved
    //  LeaveApplication; defaults to members currently on leave.
    // ══════════════════════════════════════════════════════════════════════
    public async Task<DynamicEmployeeReportRepoResult> RunLeaveAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default)
    {
        var requested = request.Columns is { Count: > 0 }
            ? request.Columns
            : LeaveReportFieldRegistry.GetDefaultVisible().Select(f => f.FieldKey).ToList();
        var effectiveColumns = ExpandLeaveColumns(requested);

        var query = _db.VwDynamicReportLeave.AsNoTracking().AsQueryable();
        query = ApplyIdSearch(query, request.IdSearchText);

        // Restricted callers are locked to Servings.
        var postingStatus = orgScopeRestricted ? "Servings" : request.PostingStatusFilter;
        if (!string.IsNullOrWhiteSpace(postingStatus))
        {
            if (postingStatus == "Supernumerary")
            {
                query = query.Where(v =>
                    v.PostingStatus == "Supernumerary"
                    || v.PostingStatus == "Pending"
                    || v.PostingStatus == "PendingForJoining");
            }
            else
            {
                query = query.Where(v => v.PostingStatus == postingStatus);
            }
        }

        if (allowedMemberTypeIds is { Count: > 0 })
        {
            var mtIds = allowedMemberTypeIds;
            query = query.Where(v => v.MemberTypeId.HasValue && mtIds.Contains(v.MemberTypeId.Value));
        }

        if (allowedEmployeeIds != null)
        {
            if (allowedEmployeeIds.Count == 0)
                query = query.Where(_ => false);
            else
                query = query.Where(v => allowedEmployeeIds.Contains(v.EmployeeID));
        }

        // Leave-window filter. With an explicit From/To, keep applications whose
        // leave window OVERLAPS [from, to]. With neither, default to members
        // CURRENTLY on leave (today within the window).
        var hasFrom = DateOnly.TryParse(request.LeaveDateFrom, out var lFrom);
        var hasTo = DateOnly.TryParse(request.LeaveDateTo, out var lTo);
        if (hasFrom || hasTo)
        {
            if (hasFrom)
                query = query.Where(v => v.LeaveTo == null || v.LeaveTo >= lFrom);
            if (hasTo)
                query = query.Where(v => v.LeaveFrom == null || v.LeaveFrom <= lTo);
        }
        else
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            query = query.Where(v =>
                (v.LeaveFrom == null || v.LeaveFrom <= today)
                && (v.LeaveTo == null || v.LeaveTo >= today));
        }

        if (request.Criteria != null)
        {
            foreach (var c in request.Criteria)
            {
                var def = LeaveReportFieldRegistry.GetField(c.FieldKey);
                if (def == null || string.IsNullOrEmpty(def.EntityProperty)) continue;
                query = ApplyLeaveCriterion(query, def, c);
            }
        }

        // Canonical order: Mother Org → Rank → Corps → Trade, then leave date.
        var ordered = ApplyLeaveOrder(query, request);

        var total = await query.CountAsync(cancellationToken);
        if (total == 0)
        {
            return new DynamicEmployeeReportRepoResult
            {
                Items = new List<Dictionary<string, object>>(),
                TotalCount = 0,
                Columns = requested,
            };
        }

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));

        var rows = await ordered.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);
        var items = rows.Select(r => ProjectLeaveRow(r, effectiveColumns)).ToList();
        return new DynamicEmployeeReportRepoResult
        {
            Items = items,
            TotalCount = total,
            Columns = requested,
        };
    }

    private static List<string> ExpandLeaveColumns(IEnumerable<string> requested)
    {
        var result = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var key in requested)
        {
            var def = LeaveReportFieldRegistry.GetField(key);
            if (def == null) continue;
            if (def.UnderlyingFields != null)
            {
                foreach (var u in def.UnderlyingFields)
                {
                    if (seen.Add(u)) result.Add(u);
                }
            }
            if (seen.Add(def.FieldKey)) result.Add(def.FieldKey);
        }
        return result;
    }

    private static readonly Dictionary<string, PropertyInfo> _leavePropCache =
        typeof(DynamicReportLeaveView)
            .GetProperties()
            .ToDictionary(p => p.Name, StringComparer.Ordinal);

    private static Dictionary<string, object> ProjectLeaveRow(
        DynamicReportLeaveView row,
        List<string> columnKeys)
    {
        var result = new Dictionary<string, object>(columnKeys.Count + 3);
        result["employeeId"]   = row.EmployeeID;
        result["memberTypeId"] = row.MemberTypeId;
        result["rmks"]         = row.LeaveRemarks;
        foreach (var key in columnKeys)
        {
            var def = LeaveReportFieldRegistry.GetField(key);
            if (def == null) continue;
            var displayProp = def.DisplayProperty ?? def.EntityProperty;
            if (string.IsNullOrEmpty(displayProp)) continue;
            if (_leavePropCache.TryGetValue(displayProp, out var prop))
                result[key] = prop.GetValue(row);
            if (!string.IsNullOrEmpty(def.DisplayPropertyBN)
                && _leavePropCache.TryGetValue(def.DisplayPropertyBN, out var propBN))
            {
                result[key + "BN"] = propBN.GetValue(row);
            }
        }
        return result;
    }

    // Instance (not static) — the rabRankEquivalent sentinel needs _db to
    // EXISTS against RankEquivalent.
    private IQueryable<DynamicReportLeaveView> ApplyLeaveCriterion(
        IQueryable<DynamicReportLeaveView> query,
        ReportFieldDefinition def,
        DynamicSearchCriterion c)
    {
        var prop = def.EntityProperty;
        switch (def.FieldType)
        {
            case ReportFieldType.Text when !string.IsNullOrWhiteSpace(c.TextValue):
                return prop switch
                {
                    "RABID"         => query.Where(v => v.RABID == c.TextValue),
                    "ServiceId"     => query.Where(v => v.ServiceId == c.TextValue),
                    "NID"           => query.Where(v => v.NID == c.TextValue || v.NIDOld == c.TextValue),
                    "NameEnglish"   => query.Where(v => v.NameEnglish != null && v.NameEnglish.Contains(c.TextValue)),
                    "NameBangla"    => query.Where(v => v.NameBangla != null && v.NameBangla.Contains(c.TextValue)),
                    "MobileNo"      => query.Where(v => v.MobileNo != null && v.MobileNo.Contains(c.TextValue)),
                    "Email"         => query.Where(v => v.Email != null && v.Email.Contains(c.TextValue)),
                    "BloodGroup"    => query.Where(v => v.BloodGroup != null && v.BloodGroup.Trim() == c.TextValue.Trim()),
                    "PostingStatus" => query.Where(v => v.PostingStatus == c.TextValue),
                    "LeaveCertificateNo" => query.Where(v => v.LeaveCertificateNo != null && v.LeaveCertificateNo.Contains(c.TextValue)),
                    _ => query
                };

            case ReportFieldType.ExactId when c.IdValues != null && c.IdValues.Count > 0:
            {
                var ids = c.IdValues;
                return prop switch
                {
                    "CorpsId"              => query.Where(v => v.CorpsId != null && ids.Contains(v.CorpsId.Value)),
                    "TradeId"              => query.Where(v => v.TradeId != null && ids.Contains(v.TradeId.Value)),
                    "MotherOrganizationId" => query.Where(v => v.MotherOrganizationId != null && ids.Contains(v.MotherOrganizationId.Value)),
                    "ArmyRankId"           => query.Where(v => v.ArmyRankId != null && ids.Contains(v.ArmyRankId.Value)),
                    "AppointmentId"        => query.Where(v => v.AppointmentId != null && ids.Contains(v.AppointmentId.Value)),
                    "MemberTypeId"         => query.Where(v => v.MemberTypeId != null && ids.Contains(v.MemberTypeId.Value)),
                    "MotherUnitId"         => query.Where(v => v.MotherUnitId != null && ids.Contains(v.MotherUnitId.Value)),
                    "RABUnitId"            => query.Where(v => v.RABUnitId != null && ids.Contains(v.RABUnitId.Value)),
                    "RABOrgNodeAny"         => query.Where(v => (v.RABUnitId != null && ids.Contains(v.RABUnitId.Value)) || (v.RABWingId != null && ids.Contains(v.RABWingId.Value)) || (v.RABBranchId != null && ids.Contains(v.RABBranchId.Value)) || (v.RABSubBranchId != null && ids.Contains(v.RABSubBranchId.Value)) || (v.RABSectionId != null && ids.Contains(v.RABSectionId.Value)) || (v.RABSubSectionId != null && ids.Contains(v.RABSubSectionId.Value))),
                    "OfficerTypeId"        => query.Where(v => v.OfficerTypeId != null && ids.Contains(v.OfficerTypeId.Value)),
                    "LeaveTypeId"          => query.Where(v => v.LeaveTypeId != null && ids.Contains(v.LeaveTypeId.Value)),
                    // "Employee's ArmyRank is equivalent to ANY of the picked
                    // RAB rank tiers" — EXISTS against RankEquivalent.
                    "RabRankEquivalentMatchId" => query.Where(v =>
                        v.ArmyRankId != null
                        && _db.RankEquivalent.Any(r =>
                            ids.Contains(r.EquivalentNameID)
                            && r.MotherOrgRankId == v.ArmyRankId.Value)),
                    _ => query
                };
            }

            case ReportFieldType.ExactId when c.IdValue.HasValue && c.IdValue.Value > 0:
                return prop switch
                {
                    "PrefixId"             => query.Where(v => v.PrefixId == c.IdValue.Value),
                    "AppointmentId"        => query.Where(v => v.AppointmentId == c.IdValue.Value),
                    "MemberTypeId"         => query.Where(v => v.MemberTypeId == c.IdValue.Value),
                    "MotherOrganizationId" => query.Where(v => v.MotherOrganizationId == c.IdValue.Value),
                    "ArmyRankId"           => query.Where(v => v.ArmyRankId == c.IdValue.Value),
                    "CorpsId"              => query.Where(v => v.CorpsId == c.IdValue.Value),
                    "TradeId"              => query.Where(v => v.TradeId == c.IdValue.Value),
                    "GenderId"             => query.Where(v => v.GenderId == c.IdValue.Value),
                    "MotherUnitId"         => query.Where(v => v.MotherUnitId == c.IdValue.Value),
                    "RABUnitId"            => query.Where(v => v.RABUnitId == c.IdValue.Value),
                    "RABOrgNodeAny"         => query.Where(v => v.RABUnitId == c.IdValue.Value || v.RABWingId == c.IdValue.Value || v.RABBranchId == c.IdValue.Value || v.RABSubBranchId == c.IdValue.Value || v.RABSectionId == c.IdValue.Value || v.RABSubSectionId == c.IdValue.Value),
                    "ReligionId"           => query.Where(v => v.ReligionId == c.IdValue.Value),
                    "MaritalStatusId"      => query.Where(v => v.MaritalStatusId == c.IdValue.Value),
                    "OfficerTypeId"        => query.Where(v => v.OfficerTypeId == c.IdValue.Value),
                    "LeaveTypeId"          => query.Where(v => v.LeaveTypeId == c.IdValue.Value),
                    // Single-tier form of the multi-value case above.
                    "RabRankEquivalentMatchId" => query.Where(v =>
                        v.ArmyRankId != null
                        && _db.RankEquivalent.Any(r =>
                            r.EquivalentNameID == c.IdValue.Value
                            && r.MotherOrgRankId == v.ArmyRankId.Value)),
                    _ => query
                };

            case ReportFieldType.DateRange:
                if (c.DateFrom.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"              => query.Where(v => v.DOB              >= c.DateFrom.Value),
                        "DateOfCommission" => query.Where(v => v.DateOfCommission >= c.DateFrom.Value),
                        "JoiningDate"      => query.Where(v => v.JoiningDate      >= c.DateFrom.Value),
                        "LeaveTo"          => query.Where(v => v.LeaveTo          >= c.DateFrom.Value),
                        "LeaveFrom"        => query.Where(v => v.LeaveFrom        >= c.DateFrom.Value),
                        _ => query
                    };
                }
                if (c.DateTo.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"              => query.Where(v => v.DOB              <= c.DateTo.Value),
                        "DateOfCommission" => query.Where(v => v.DateOfCommission <= c.DateTo.Value),
                        "JoiningDate"      => query.Where(v => v.JoiningDate      <= c.DateTo.Value),
                        "LeaveTo"          => query.Where(v => v.LeaveTo          <= c.DateTo.Value),
                        "LeaveFrom"        => query.Where(v => v.LeaveFrom        <= c.DateTo.Value),
                        _ => query
                    };
                }
                return query;

            default:
                return query;
        }
    }

    // ══════════════════════════════════════════════════════════════════════
    //  Present-Status report — latest status per member, filtered by the
    //  selected PresentStatusType (null/empty = all statuses).
    // ══════════════════════════════════════════════════════════════════════
    public async Task<DynamicEmployeeReportRepoResult> RunPresentStatusAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default)
    {
        var requested = request.Columns is { Count: > 0 }
            ? request.Columns
            : PresentStatusReportFieldRegistry.GetDefaultVisible().Select(f => f.FieldKey).ToList();
        var effectiveColumns = ExpandPresentStatusColumns(requested);

        var query = _db.VwDynamicReportPresentStatus.AsNoTracking().AsQueryable();
        query = ApplyIdSearch(query, request.IdSearchText);

        // Selected status type (null/empty = all). This is the report's primary
        // selector ("Report Type").
        if (!string.IsNullOrWhiteSpace(request.PresentStatusTypeFilter))
        {
            var st = request.PresentStatusTypeFilter;
            query = query.Where(v => v.PresentStatusType == st);
        }

        if (allowedMemberTypeIds is { Count: > 0 })
        {
            var mtIds = allowedMemberTypeIds;
            query = query.Where(v => v.MemberTypeId.HasValue && mtIds.Contains(v.MemberTypeId.Value));
        }

        if (allowedEmployeeIds != null)
        {
            if (allowedEmployeeIds.Count == 0)
                query = query.Where(_ => false);
            else
                query = query.Where(v => allowedEmployeeIds.Contains(v.EmployeeID));
        }

        if (request.Criteria != null)
        {
            foreach (var c in request.Criteria)
            {
                var def = PresentStatusReportFieldRegistry.GetField(c.FieldKey);
                if (def == null || string.IsNullOrEmpty(def.EntityProperty)) continue;
                query = ApplyPresentStatusCriterion(query, def, c);
            }
        }

        // Canonical order: Mother Org → Rank → Corps → Trade, then status date.
        var ordered = ApplyPresentStatusOrder(query, request);

        var total = await query.CountAsync(cancellationToken);
        if (total == 0)
        {
            return new DynamicEmployeeReportRepoResult
            {
                Items = new List<Dictionary<string, object>>(),
                TotalCount = 0,
                Columns = requested,
            };
        }

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));

        var rows = await ordered.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);
        var items = rows.Select(r => ProjectPresentStatusRow(r, effectiveColumns)).ToList();
        if (request.Columns != null
            && request.Columns.Contains("rmks", StringComparer.OrdinalIgnoreCase)
            && items.Count > 0)
        {
            await EnrichAdditionalRemarksAsync(items, cancellationToken);
        }
        // Use the member-type report's combined EN/BN remarks when requested.
        if (requested.Contains("allRemarks", StringComparer.OrdinalIgnoreCase)
            && items.Count > 0)
        {
            await EnrichAllRemarksAsync(items, cancellationToken);
        }
        return new DynamicEmployeeReportRepoResult
        {
            Items = items,
            TotalCount = total,
            Columns = requested,
        };
    }

    private static List<string> ExpandPresentStatusColumns(IEnumerable<string> requested)
    {
        var result = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var key in requested)
        {
            var def = PresentStatusReportFieldRegistry.GetField(key);
            if (def == null) continue;
            if (def.UnderlyingFields != null)
            {
                foreach (var u in def.UnderlyingFields)
                {
                    if (seen.Add(u)) result.Add(u);
                }
            }
            if (seen.Add(def.FieldKey)) result.Add(def.FieldKey);
        }
        return result;
    }

    private static readonly Dictionary<string, PropertyInfo> _presentStatusPropCache =
        typeof(DynamicReportPresentStatusView)
            .GetProperties()
            .ToDictionary(p => p.Name, StringComparer.Ordinal);

    private static Dictionary<string, object> ProjectPresentStatusRow(
        DynamicReportPresentStatusView row,
        List<string> columnKeys)
    {
        var result = new Dictionary<string, object>(columnKeys.Count + 2);
        result["employeeId"]   = row.EmployeeID;
        result["memberTypeId"] = row.MemberTypeId;
        foreach (var key in columnKeys)
        {
            var def = PresentStatusReportFieldRegistry.GetField(key);
            if (def == null) continue;
            var displayProp = def.DisplayProperty ?? def.EntityProperty;
            if (string.IsNullOrEmpty(displayProp)) continue;
            if (_presentStatusPropCache.TryGetValue(displayProp, out var prop))
                result[key] = prop.GetValue(row);
            if (!string.IsNullOrEmpty(def.DisplayPropertyBN)
                && _presentStatusPropCache.TryGetValue(def.DisplayPropertyBN, out var propBN))
            {
                result[key + "BN"] = propBN.GetValue(row);
            }
        }
        return result;
    }

    // Instance (not static) — the rabRankEquivalent sentinel needs _db to
    // EXISTS against RankEquivalent.
    private IQueryable<DynamicReportPresentStatusView> ApplyPresentStatusCriterion(
        IQueryable<DynamicReportPresentStatusView> query,
        ReportFieldDefinition def,
        DynamicSearchCriterion c)
    {
        var prop = def.EntityProperty;
        switch (def.FieldType)
        {
            case ReportFieldType.Text when !string.IsNullOrWhiteSpace(c.TextValue):
                return prop switch
                {
                    "RABID"        => query.Where(v => v.RABID == c.TextValue),
                    "ServiceId"    => query.Where(v => v.ServiceId == c.TextValue),
                    "NID"          => query.Where(v => v.NID == c.TextValue || v.NIDOld == c.TextValue),
                    "NameEnglish"  => query.Where(v => v.NameEnglish != null && v.NameEnglish.Contains(c.TextValue)),
                    "NameBangla"   => query.Where(v => v.NameBangla != null && v.NameBangla.Contains(c.TextValue)),
                    "MobileNo"     => query.Where(v => v.MobileNo != null && v.MobileNo.Contains(c.TextValue)),
                    "Email"        => query.Where(v => v.Email != null && v.Email.Contains(c.TextValue)),
                    "BloodGroup"   => query.Where(v => v.BloodGroup != null && v.BloodGroup.Trim() == c.TextValue.Trim()),
                    "RABUnit"      => query.Where(v => v.RABUnit != null && v.RABUnit.Contains(c.TextValue)),
                    _ => query
                };

            case ReportFieldType.ExactId when c.IdValues != null && c.IdValues.Count > 0:
            {
                var ids = c.IdValues;
                return prop switch
                {
                    "CorpsId"              => query.Where(v => v.CorpsId != null && ids.Contains(v.CorpsId.Value)),
                    "TradeId"              => query.Where(v => v.TradeId != null && ids.Contains(v.TradeId.Value)),
                    "MotherOrganizationId" => query.Where(v => v.MotherOrganizationId != null && ids.Contains(v.MotherOrganizationId.Value)),
                    "ArmyRankId"           => query.Where(v => v.ArmyRankId != null && ids.Contains(v.ArmyRankId.Value)),
                    "AppointmentId"        => query.Where(v => v.AppointmentId != null && ids.Contains(v.AppointmentId.Value)),
                    "MemberTypeId"         => query.Where(v => v.MemberTypeId != null && ids.Contains(v.MemberTypeId.Value)),
                    "MotherUnitId"         => query.Where(v => v.MotherUnitId != null && ids.Contains(v.MotherUnitId.Value)),
                    "RABUnitId"            => query.Where(v => v.RABUnitId != null && ids.Contains(v.RABUnitId.Value)),
                    "RABOrgNodeAny"         => query.Where(v => (v.RABUnitId != null && ids.Contains(v.RABUnitId.Value)) || (v.RABWingId != null && ids.Contains(v.RABWingId.Value)) || (v.RABBranchId != null && ids.Contains(v.RABBranchId.Value)) || (v.RABSubBranchId != null && ids.Contains(v.RABSubBranchId.Value)) || (v.RABSectionId != null && ids.Contains(v.RABSectionId.Value)) || (v.RABSubSectionId != null && ids.Contains(v.RABSubSectionId.Value))),
                    "OfficerTypeId"        => query.Where(v => v.OfficerTypeId != null && ids.Contains(v.OfficerTypeId.Value)),
                    // "Employee's ArmyRank is equivalent to ANY of the picked
                    // RAB rank tiers" — EXISTS against RankEquivalent.
                    "RabRankEquivalentMatchId" => query.Where(v =>
                        v.ArmyRankId != null
                        && _db.RankEquivalent.Any(r =>
                            ids.Contains(r.EquivalentNameID)
                            && r.MotherOrgRankId == v.ArmyRankId.Value)),
                    _ => query
                };
            }

            case ReportFieldType.ExactId when c.IdValue.HasValue && c.IdValue.Value > 0:
                return prop switch
                {
                    "PrefixId"             => query.Where(v => v.PrefixId == c.IdValue.Value),
                    "AppointmentId"        => query.Where(v => v.AppointmentId == c.IdValue.Value),
                    "MemberTypeId"         => query.Where(v => v.MemberTypeId == c.IdValue.Value),
                    "MotherOrganizationId" => query.Where(v => v.MotherOrganizationId == c.IdValue.Value),
                    "ArmyRankId"           => query.Where(v => v.ArmyRankId == c.IdValue.Value),
                    "CorpsId"              => query.Where(v => v.CorpsId == c.IdValue.Value),
                    "TradeId"              => query.Where(v => v.TradeId == c.IdValue.Value),
                    "GenderId"             => query.Where(v => v.GenderId == c.IdValue.Value),
                    "MotherUnitId"         => query.Where(v => v.MotherUnitId == c.IdValue.Value),
                    "RABUnitId"            => query.Where(v => v.RABUnitId == c.IdValue.Value),
                    "RABOrgNodeAny"         => query.Where(v => v.RABUnitId == c.IdValue.Value || v.RABWingId == c.IdValue.Value || v.RABBranchId == c.IdValue.Value || v.RABSubBranchId == c.IdValue.Value || v.RABSectionId == c.IdValue.Value || v.RABSubSectionId == c.IdValue.Value),
                    "ReligionId"           => query.Where(v => v.ReligionId == c.IdValue.Value),
                    "MaritalStatusId"      => query.Where(v => v.MaritalStatusId == c.IdValue.Value),
                    "OfficerTypeId"        => query.Where(v => v.OfficerTypeId == c.IdValue.Value),
                    // Single-tier form of the multi-value case above.
                    "RabRankEquivalentMatchId" => query.Where(v =>
                        v.ArmyRankId != null
                        && _db.RankEquivalent.Any(r =>
                            r.EquivalentNameID == c.IdValue.Value
                            && r.MotherOrgRankId == v.ArmyRankId.Value)),
                    _ => query
                };

            case ReportFieldType.DateRange:
                if (c.DateFrom.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"               => query.Where(v => v.DOB               >= c.DateFrom.Value),
                        "JoiningDate"       => query.Where(v => v.JoiningDate       >= c.DateFrom.Value),
                        "PresentStatusDate" => query.Where(v => v.PresentStatusDate >= c.DateFrom.Value),
                        _ => query
                    };
                }
                if (c.DateTo.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"               => query.Where(v => v.DOB               <= c.DateTo.Value),
                        "JoiningDate"       => query.Where(v => v.JoiningDate       <= c.DateTo.Value),
                        "PresentStatusDate" => query.Where(v => v.PresentStatusDate <= c.DateTo.Value),
                        _ => query
                    };
                }
                return query;

            default:
                return query;
        }
    }

    // ══════════════════════════════════════════════════════════════════════
    //  Punishment report (#23) — one row per (employee × discipline record).
    //  Member-type access scope is intentionally NOT applied.
    // ══════════════════════════════════════════════════════════════════════
    public async Task<DynamicEmployeeReportRepoResult> RunPunishmentAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default)
    {
        var requested = request.Columns is { Count: > 0 }
            ? request.Columns
            : PunishmentReportFieldRegistry.GetDefaultVisible().Select(f => f.FieldKey).ToList();
        var effectiveColumns = ExpandPunishmentColumns(requested);

        var query = _db.VwDynamicReportPunishment.AsNoTracking().AsQueryable();
        query = ApplyIdSearch(query, request.IdSearchText);

        // Optional posting-status filter (restricted callers locked to Servings).
        var postingStatus = orgScopeRestricted ? "Servings" : request.PostingStatusFilter;
        if (!string.IsNullOrWhiteSpace(postingStatus))
        {
            if (postingStatus == "Supernumerary")
            {
                query = query.Where(v =>
                    v.PostingStatus == "Supernumerary"
                    || v.PostingStatus == "Pending"
                    || v.PostingStatus == "PendingForJoining");
            }
            else
            {
                query = query.Where(v => v.PostingStatus == postingStatus);
            }
        }

        // NOTE: member-type access scope is deliberately NOT applied for this report.

        if (allowedEmployeeIds != null)
        {
            if (allowedEmployeeIds.Count == 0)
                query = query.Where(_ => false);
            else
                query = query.Where(v => allowedEmployeeIds.Contains(v.EmployeeID));
        }

        if (request.Criteria != null)
        {
            foreach (var c in request.Criteria)
            {
                var def = PunishmentReportFieldRegistry.GetField(c.FieldKey);
                if (def == null || string.IsNullOrEmpty(def.EntityProperty)) continue;
                query = ApplyPunishmentCriterion(query, def, c);
            }
        }

        // Canonical order: Mother Org → Rank → Corps → Trade, then punishment date.
        var ordered = ApplyPunishmentOrder(query, request);

        var total = await query.CountAsync(cancellationToken);
        if (total == 0)
        {
            return new DynamicEmployeeReportRepoResult
            {
                Items = new List<Dictionary<string, object>>(),
                TotalCount = 0,
                Columns = requested,
            };
        }

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));

        var rows = await ordered.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);
        var items = rows.Select(r => ProjectPunishmentRow(r, effectiveColumns)).ToList();
        return new DynamicEmployeeReportRepoResult
        {
            Items = items,
            TotalCount = total,
            Columns = requested,
        };
    }

    private static List<string> ExpandPunishmentColumns(IEnumerable<string> requested)
    {
        var result = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var key in requested)
        {
            var def = PunishmentReportFieldRegistry.GetField(key);
            if (def == null) continue;
            if (def.UnderlyingFields != null)
            {
                foreach (var u in def.UnderlyingFields)
                {
                    if (seen.Add(u)) result.Add(u);
                }
            }
            if (seen.Add(def.FieldKey)) result.Add(def.FieldKey);
        }
        return result;
    }

    private static readonly Dictionary<string, PropertyInfo> _punishmentPropCache =
        typeof(DynamicReportPunishmentView)
            .GetProperties()
            .ToDictionary(p => p.Name, StringComparer.Ordinal);

    private static Dictionary<string, object> ProjectPunishmentRow(
        DynamicReportPunishmentView row,
        List<string> columnKeys)
    {
        var result = new Dictionary<string, object>(columnKeys.Count + 3);
        result["employeeId"]   = row.EmployeeID;
        result["memberTypeId"] = row.MemberTypeId;
        result["rmks"]         = row.DisciplineRemarks;
        result["isRTU"]        = row.IsRTU;
        foreach (var key in columnKeys)
        {
            var def = PunishmentReportFieldRegistry.GetField(key);
            if (def == null) continue;
            var displayProp = def.DisplayProperty ?? def.EntityProperty;
            if (string.IsNullOrEmpty(displayProp)) continue;
            if (_punishmentPropCache.TryGetValue(displayProp, out var prop))
                result[key] = prop.GetValue(row);
            if (!string.IsNullOrEmpty(def.DisplayPropertyBN)
                && _punishmentPropCache.TryGetValue(def.DisplayPropertyBN, out var propBN))
            {
                result[key + "BN"] = propBN.GetValue(row);
            }
        }
        return result;
    }

    // Instance (not static) — the rabRankEquivalent sentinel needs _db to
    // EXISTS against RankEquivalent.
    private IQueryable<DynamicReportPunishmentView> ApplyPunishmentCriterion(
        IQueryable<DynamicReportPunishmentView> query,
        ReportFieldDefinition def,
        DynamicSearchCriterion c)
    {
        var prop = def.EntityProperty;
        switch (def.FieldType)
        {
            case ReportFieldType.Text when !string.IsNullOrWhiteSpace(c.TextValue):
                return prop switch
                {
                    "RABID"          => query.Where(v => v.RABID == c.TextValue),
                    "ServiceId"      => query.Where(v => v.ServiceId == c.TextValue),
                    "NID"            => query.Where(v => v.NID == c.TextValue || v.NIDOld == c.TextValue),
                    "NameEnglish"    => query.Where(v => v.NameEnglish != null && v.NameEnglish.Contains(c.TextValue)),
                    "NameBangla"     => query.Where(v => v.NameBangla != null && v.NameBangla.Contains(c.TextValue)),
                    "MobileNo"       => query.Where(v => v.MobileNo != null && v.MobileNo.Contains(c.TextValue)),
                    "Email"          => query.Where(v => v.Email != null && v.Email.Contains(c.TextValue)),
                    "BloodGroup"     => query.Where(v => v.BloodGroup != null && v.BloodGroup.Trim() == c.TextValue.Trim()),
                    "PostingStatus"  => query.Where(v => v.PostingStatus == c.TextValue),
                    "OffenseDetails" => query.Where(v => v.OffenseDetails != null && v.OffenseDetails.Contains(c.TextValue)),
                    _ => query
                };

            case ReportFieldType.ExactId when c.IdValues != null && c.IdValues.Count > 0:
            {
                var ids = c.IdValues;
                return prop switch
                {
                    "CorpsId"              => query.Where(v => v.CorpsId != null && ids.Contains(v.CorpsId.Value)),
                    "TradeId"              => query.Where(v => v.TradeId != null && ids.Contains(v.TradeId.Value)),
                    "MotherOrganizationId" => query.Where(v => v.MotherOrganizationId != null && ids.Contains(v.MotherOrganizationId.Value)),
                    "ArmyRankId"           => query.Where(v => v.ArmyRankId != null && ids.Contains(v.ArmyRankId.Value)),
                    "AppointmentId"        => query.Where(v => v.AppointmentId != null && ids.Contains(v.AppointmentId.Value)),
                    "MemberTypeId"         => query.Where(v => v.MemberTypeId != null && ids.Contains(v.MemberTypeId.Value)),
                    "MotherUnitId"         => query.Where(v => v.MotherUnitId != null && ids.Contains(v.MotherUnitId.Value)),
                    "RABUnitId"            => query.Where(v => v.RABUnitId != null && ids.Contains(v.RABUnitId.Value)),
                    "RABOrgNodeAny"         => query.Where(v => (v.RABUnitId != null && ids.Contains(v.RABUnitId.Value)) || (v.RABWingId != null && ids.Contains(v.RABWingId.Value)) || (v.RABBranchId != null && ids.Contains(v.RABBranchId.Value)) || (v.RABSubBranchId != null && ids.Contains(v.RABSubBranchId.Value)) || (v.RABSectionId != null && ids.Contains(v.RABSectionId.Value)) || (v.RABSubSectionId != null && ids.Contains(v.RABSubSectionId.Value))),
                    "OfficerTypeId"        => query.Where(v => v.OfficerTypeId != null && ids.Contains(v.OfficerTypeId.Value)),
                    "OffenseTypeId"        => query.Where(v => v.OffenseTypeId != null && ids.Contains(v.OffenseTypeId.Value)),
                    "BriefStatementOfOffenceId" => query.Where(v => v.BriefStatementOfOffenceId != null && ids.Contains(v.BriefStatementOfOffenceId.Value)),
                    "PunishmentTypeRABId"  => query.Where(v => v.PunishmentTypeRABId != null && ids.Contains(v.PunishmentTypeRABId.Value)),
                    // "Employee's ArmyRank is equivalent to ANY of the picked
                    // RAB rank tiers" — EXISTS against RankEquivalent.
                    "RabRankEquivalentMatchId" => query.Where(v =>
                        v.ArmyRankId != null
                        && _db.RankEquivalent.Any(r =>
                            ids.Contains(r.EquivalentNameID)
                            && r.MotherOrgRankId == v.ArmyRankId.Value)),
                    _ => query
                };
            }

            case ReportFieldType.ExactId when c.IdValue.HasValue && c.IdValue.Value > 0:
                return prop switch
                {
                    "PrefixId"             => query.Where(v => v.PrefixId == c.IdValue.Value),
                    "AppointmentId"        => query.Where(v => v.AppointmentId == c.IdValue.Value),
                    "MemberTypeId"         => query.Where(v => v.MemberTypeId == c.IdValue.Value),
                    "MotherOrganizationId" => query.Where(v => v.MotherOrganizationId == c.IdValue.Value),
                    "ArmyRankId"           => query.Where(v => v.ArmyRankId == c.IdValue.Value),
                    "CorpsId"              => query.Where(v => v.CorpsId == c.IdValue.Value),
                    "TradeId"              => query.Where(v => v.TradeId == c.IdValue.Value),
                    "GenderId"             => query.Where(v => v.GenderId == c.IdValue.Value),
                    "MotherUnitId"         => query.Where(v => v.MotherUnitId == c.IdValue.Value),
                    "RABUnitId"            => query.Where(v => v.RABUnitId == c.IdValue.Value),
                    "RABOrgNodeAny"         => query.Where(v => v.RABUnitId == c.IdValue.Value || v.RABWingId == c.IdValue.Value || v.RABBranchId == c.IdValue.Value || v.RABSubBranchId == c.IdValue.Value || v.RABSectionId == c.IdValue.Value || v.RABSubSectionId == c.IdValue.Value),
                    "ReligionId"           => query.Where(v => v.ReligionId == c.IdValue.Value),
                    "MaritalStatusId"      => query.Where(v => v.MaritalStatusId == c.IdValue.Value),
                    "OfficerTypeId"        => query.Where(v => v.OfficerTypeId == c.IdValue.Value),
                    "OffenseTypeId"        => query.Where(v => v.OffenseTypeId == c.IdValue.Value),
                    "BriefStatementOfOffenceId" => query.Where(v => v.BriefStatementOfOffenceId == c.IdValue.Value),
                    "PunishmentTypeRABId"  => query.Where(v => v.PunishmentTypeRABId == c.IdValue.Value),
                    // Single-tier form of the multi-value case above.
                    "RabRankEquivalentMatchId" => query.Where(v =>
                        v.ArmyRankId != null
                        && _db.RankEquivalent.Any(r =>
                            r.EquivalentNameID == c.IdValue.Value
                            && r.MotherOrgRankId == v.ArmyRankId.Value)),
                    _ => query
                };

            case ReportFieldType.DateRange:
                if (c.DateFrom.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"               => query.Where(v => v.DOB                >= c.DateFrom.Value),
                        "OffenseDate"       => query.Where(v => v.OffenseDate        >= c.DateFrom.Value),
                        "PunishmentDateRAB" => query.Where(v => v.PunishmentDateRAB  >= c.DateFrom.Value),
                        "PunishmentDateMO"  => query.Where(v => v.PunishmentDateMO   >= c.DateFrom.Value),
                        _ => query
                    };
                }
                if (c.DateTo.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"               => query.Where(v => v.DOB                <= c.DateTo.Value),
                        "OffenseDate"       => query.Where(v => v.OffenseDate        <= c.DateTo.Value),
                        "PunishmentDateRAB" => query.Where(v => v.PunishmentDateRAB  <= c.DateTo.Value),
                        "PunishmentDateMO"  => query.Where(v => v.PunishmentDateMO   <= c.DateTo.Value),
                        _ => query
                    };
                }
                return query;

            case ReportFieldType.Boolean:
                if (prop == "IsRTU" && (c.IdValue == 1 || string.Equals(c.TextValue, "true", StringComparison.OrdinalIgnoreCase)))
                    return query.Where(v => v.IsRTU);
                if (prop == "PunishmentTypeMotherOrgId")
                {
                    if (string.Equals(c.TextValue, "Yes", StringComparison.OrdinalIgnoreCase) || c.IdValue == 1)
                        return query.Where(v => v.PunishmentTypeMotherOrgId != null);
                    if (string.Equals(c.TextValue, "No", StringComparison.OrdinalIgnoreCase) || c.IdValue == 0)
                        return query.Where(v => v.PunishmentTypeMotherOrgId == null);
                }
                return query;

            default:
                return query;
        }
    }

    private sealed class UnitDurationMemberSortKey
    {
        public int EmployeeID { get; set; }
        public int? UnitId { get; set; }
        public int? OrgId { get; set; }
        public int? RankId { get; set; }
        public int? RabRankId { get; set; }
        public int? CorpsId { get; set; }
        public int? TradeId { get; set; }
        public string ServiceId { get; set; }
    }

    private static IOrderedEnumerable<UnitDurationMemberSortKey> OrderUnitDurationMembers(
        IEnumerable<UnitDurationMemberSortKey> members, DynamicReportRequest request,
        IReadOnlyDictionary<int, int> orgSort, IReadOnlyDictionary<int, int> codeSort)
    {
        int OrgRank(int? id) => id.HasValue && orgSort.TryGetValue(id.Value, out var s) ? s : int.MaxValue;
        int CodeRank(int? id) => id.HasValue && codeSort.TryGetValue(id.Value, out var s) ? s : int.MaxValue;

        IOrderedEnumerable<UnitDurationMemberSortKey> ordered = null;
        if (string.Equals(request.ReportOrder, "UnitSeniority", StringComparison.OrdinalIgnoreCase))
            ordered = members.OrderBy(m => CodeRank(m.UnitId)).ThenBy(m => m.UnitId ?? int.MaxValue);
        if (string.Equals(request.NominalRollSeniority, "RankSeniority", StringComparison.OrdinalIgnoreCase))
            ordered = ordered == null
                ? members.OrderBy(m => CodeRank(m.RabRankId))
                : ordered.ThenBy(m => CodeRank(m.RabRankId));
        ordered = ordered == null ? members.OrderBy(m => OrgRank(m.OrgId)) : ordered.ThenBy(m => OrgRank(m.OrgId));
        return ordered
            .ThenBy(m => CodeRank(m.RankId))
            .ThenBy(m => CodeRank(m.CorpsId))
            .ThenBy(m => CodeRank(m.TradeId))
            .ThenBy(m => m.ServiceId, StringComparer.Ordinal)
            .ThenBy(m => m.EmployeeID);
    }

    /// <summary>
    /// Unit-duration-cardinality variant (one row per posting stint). Requires
    /// <c>StintUnitId</c>; optional overlap window via <c>StintOverlapFrom</c> /
    /// <c>StintOverlapTo</c>. Projects from <c>vw_DynamicReportUnitDuration</c>
    /// and resolves fields from <see cref="UnitDurationReportFieldRegistry"/>.
    /// </summary>
    public async Task<DynamicEmployeeReportRepoResult> RunUnitDurationAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default)
    {
        var requested = request.Columns is { Count: > 0 }
            ? request.Columns
            : UnitDurationReportFieldRegistry.GetDefaultVisible().Select(f => f.FieldKey).ToList();
        var effectiveColumns = ExpandUnitDurationColumns(requested);

        // Required RAB Unit(s) — no unit, no rows (matches the legacy report).
        // StintUnitIds (multi) takes precedence; fall back to single StintUnitId.
        var stintUnitIds = (request.StintUnitIds != null && request.StintUnitIds.Count > 0)
            ? request.StintUnitIds.Where(id => id > 0).Distinct().ToList()
            : (request.StintUnitId.HasValue && request.StintUnitId.Value > 0
                ? new List<int> { request.StintUnitId.Value }
                : new List<int>());
        if (stintUnitIds.Count == 0)
        {
            return new DynamicEmployeeReportRepoResult
            {
                Items = new List<Dictionary<string, object>>(),
                TotalCount = 0,
                Columns = requested,
            };
        }

        var query = _db.VwDynamicReportUnitDuration.AsNoTracking().AsQueryable();
        query = ApplyIdSearch(query, request.IdSearchText);
        query = query.Where(v => v.StintUnitId != null && stintUnitIds.Contains(v.StintUnitId.Value));

        var postingStatus = orgScopeRestricted ? "Servings" : request.PostingStatusFilter;
        if (!string.IsNullOrWhiteSpace(postingStatus))
        {
            if (postingStatus == "Supernumerary")
            {
                query = query.Where(v =>
                    v.PostingStatus == "Supernumerary"
                    || v.PostingStatus == "Pending"
                    || v.PostingStatus == "PendingForJoining");
            }
            else
            {
                query = query.Where(v => v.PostingStatus == postingStatus);
            }
        }

        if (allowedMemberTypeIds is { Count: > 0 })
        {
            var mtIds = allowedMemberTypeIds;
            query = query.Where(v => v.MemberTypeId.HasValue && mtIds.Contains(v.MemberTypeId.Value));
        }

        if (allowedEmployeeIds != null)
        {
            if (allowedEmployeeIds.Count == 0)
                query = query.Where(_ => false);
            else
                query = query.Where(v => allowedEmployeeIds.Contains(v.EmployeeID));
        }

        // Overlap: stint.ServiceFrom ≤ toDate AND (stint.ServiceTo ≥ fromDate OR open).
        if (DateOnly.TryParse(request.StintOverlapFrom, out var dFrom))
            query = query.Where(v => v.StintServiceTo == null || v.StintServiceTo.Value >= dFrom);
        if (DateOnly.TryParse(request.StintOverlapTo, out var dTo))
            query = query.Where(v => v.StintServiceFrom != null && v.StintServiceFrom.Value <= dTo);

        if (request.Criteria != null)
        {
            foreach (var c in request.Criteria)
            {
                var def = UnitDurationReportFieldRegistry.GetField(c.FieldKey);
                if (def == null || string.IsNullOrEmpty(def.EntityProperty)) continue;
                query = ApplyUnitDurationCriterion(query, def, c);
            }
        }

        // ── One row per member ────────────────────────────────────────────
        // Inclusion stays per-stint (the filtered `query` above), but rows are
        // de-duplicated to one per employee. Base fields are identical across an
        // employee's stint rows, so GroupBy + Min just picks the per-employee
        // value. (Min over each constant column is translatable; ordering by
        // correlated SortOrder subqueries after GroupBy is not, so ordering is
        // resolved in memory below.)
        var memberKeys = await query
            .GroupBy(v => v.EmployeeID)
            .Select(g => new UnitDurationMemberSortKey
            {
                EmployeeID = g.Key,
                UnitId     = g.Min(x => x.RABUnitId),
                OrgId      = g.Min(x => x.MotherOrganizationId),
                RankId     = g.Min(x => x.ArmyRankId),
                RabRankId  = g.Min(x => x.RabRankId),
                CorpsId    = g.Min(x => x.CorpsId),
                TradeId    = g.Min(x => x.TradeId),
                ServiceId  = g.Min(x => x.ServiceId),
            })
            .ToListAsync(cancellationToken);

        var total = memberKeys.Count;
        if (total == 0)
        {
            return new DynamicEmployeeReportRepoResult
            {
                Items = new List<Dictionary<string, object>>(),
                TotalCount = 0,
                Columns = requested,
            };
        }

        // Resolve sort orders once for in-memory canonical ordering.
        var orgIds = memberKeys.Where(m => m.OrgId.HasValue).Select(m => m.OrgId!.Value).Distinct().ToList();
        var codeIds = memberKeys
            .SelectMany(m => new[] { m.UnitId, m.RankId, m.RabRankId, m.CorpsId, m.TradeId })
            .Where(id => id.HasValue).Select(id => id!.Value).Distinct().ToList();
        var orgSort = await _db.MotherOrg.AsNoTracking()
            .Where(o => orgIds.Contains(o.OrgId))
            .Select(o => new { o.OrgId, o.SortOrder })
            .ToDictionaryAsync(o => o.OrgId, o => o.SortOrder ?? int.MaxValue, cancellationToken);
        var codeSort = await _db.CommonCode.AsNoTracking()
            .Where(c => codeIds.Contains(c.CodeId))
            .Select(c => new { c.CodeId, c.SortOrder })
            .ToDictionaryAsync(c => c.CodeId, c => c.SortOrder ?? int.MaxValue, cancellationToken);

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));

        var pageEmpIds = OrderUnitDurationMembers(memberKeys, request, orgSort, codeSort)
            .Skip((page - 1) * take)
            .Take(take)
            .Select(m => m.EmployeeID)
            .ToList();

        // One representative base row per employee for the column projection.
        var baseRows = await _db.VwDynamicReportUnitDuration.AsNoTracking()
            .Where(v => pageEmpIds.Contains(v.EmployeeID))
            .ToListAsync(cancellationToken);
        var repByEmp = baseRows
            .GroupBy(r => r.EmployeeID)
            .ToDictionary(g => g.Key, g => g.First());

        // Full-career service history (ALL stints, all units) for the page.
        var needHistory = effectiveColumns.Contains("serviceHistory");
        var history = needHistory
            ? await BuildServiceHistoryAsync(pageEmpIds, cancellationToken)
            : new Dictionary<int, (string en, string bn)>();

        var items = new List<Dictionary<string, object>>(pageEmpIds.Count);
        foreach (var empId in pageEmpIds)
        {
            if (!repByEmp.TryGetValue(empId, out var rep)) continue;
            var dict = ProjectUnitDurationRow(rep, effectiveColumns);
            if (needHistory)
            {
                history.TryGetValue(empId, out var h);
                dict["serviceHistory"]   = h.en;
                dict["serviceHistoryBN"] = h.bn;
            }
            items.Add(dict);
        }

        if (request.Columns != null
            && request.Columns.Contains("rmks", StringComparer.OrdinalIgnoreCase)
            && items.Count > 0)
        {
            await EnrichAdditionalRemarksAsync(items, cancellationToken);
        }
        // Use the member-type report's combined EN/BN remarks when requested.
        if (requested.Contains("allRemarks", StringComparer.OrdinalIgnoreCase)
            && items.Count > 0)
        {
            await EnrichAllRemarksAsync(items, cancellationToken);
        }

        return new DynamicEmployeeReportRepoResult
        {
            Items = items,
            TotalCount = total,
            Columns = requested,
        };
    }

    /// <summary>
    /// Builds each member's full-career RAB posting history as a single string:
    /// "<c>dd-MM-yyyy to dd-MM-yyyy (Unit), …</c>", with "<c>dd-MM-yyyy-Present
    /// (Unit)</c>" for the currently-active (or open-ended) stint. Returns both
    /// an English and a Bangla (unit names + Bengali digits) rendering.
    /// </summary>
    private async Task<Dictionary<int, (string en, string bn)>> BuildServiceHistoryAsync(
        List<int> employeeIds,
        CancellationToken cancellationToken)
    {
        var result = new Dictionary<int, (string en, string bn)>(employeeIds.Count);
        if (employeeIds.Count == 0) return result;

        var stints = await _db.PreviousRABServiceInfo.AsNoTracking()
            .Where(p => employeeIds.Contains(p.EmployeeID))
            .Select(p => new
            {
                p.EmployeeID,
                p.ServiceFrom,
                p.ServiceTo,
                p.IsCurrentlyActive,
                p.RABUnitCodeId,
                p.PreviousRABServiceID,
            })
            .ToListAsync(cancellationToken);

        var unitIds = stints.Where(s => s.RABUnitCodeId.HasValue)
            .Select(s => s.RABUnitCodeId!.Value).Distinct().ToList();
        var units = await _db.CommonCode.AsNoTracking()
            .Where(c => unitIds.Contains(c.CodeId)
                && (c.CodeType == "RABUNIT" || c.CodeType == "RabUnit"))
            .Select(c => new { c.CodeId, c.CodeValueEN, c.CodeValueBN })
            .ToListAsync(cancellationToken);
        var unitEn = units.ToDictionary(u => u.CodeId, u => u.CodeValueEN);
        var unitBn = units.ToDictionary(u => u.CodeId, u => u.CodeValueBN);

        foreach (var grp in stints.GroupBy(s => s.EmployeeID))
        {
            var ordered = grp
                .OrderBy(s => s.ServiceFrom ?? DateOnly.MaxValue)
                .ThenBy(s => s.PreviousRABServiceID)
                .ToList();

            var enParts = new List<string>(ordered.Count);
            var bnParts = new List<string>(ordered.Count);
            foreach (var s in ordered)
            {
                string enUnit = s.RABUnitCodeId.HasValue && unitEn.TryGetValue(s.RABUnitCodeId.Value, out var ue) ? ue : null;
                string bnUnit = s.RABUnitCodeId.HasValue && unitBn.TryGetValue(s.RABUnitCodeId.Value, out var ub) ? ub : null;
                enParts.Add(FormatStint(s.ServiceFrom, s.ServiceTo, s.IsCurrentlyActive, enUnit, bangla: false));
                bnParts.Add(FormatStint(s.ServiceFrom, s.ServiceTo, s.IsCurrentlyActive, bnUnit ?? enUnit, bangla: true));
            }
            // One stint per line ("\n"); the UI/exports render the line breaks.
            result[grp.Key] = (string.Join("\n", enParts), string.Join("\n", bnParts));
        }
        return result;
    }

    // Renders one stint as "<from> to <to> [<Unit>]", or "<from> to Present
    // [<Unit>]" for the currently-active/open stint.
    private static string FormatStint(DateOnly? from, DateOnly? to, bool isActive, string unit, bool bangla)
    {
        var fromStr = FormatStintDate(from, bangla);
        var connector = bangla ? "হইতে" : "to";
        var endStr = (to == null || isActive)
            ? (bangla ? "বর্তমান" : "Present")
            : FormatStintDate(to, bangla);
        var unitLabel = string.IsNullOrWhiteSpace(unit)
            ? (bangla ? "অজানা ইউনিট" : "Unknown Unit")
            : unit;
        return $"{fromStr} {connector} {endStr} [{unitLabel}]";
    }

    private static readonly char[] _bnDigits = { '০', '১', '২', '৩', '৪', '৫', '৬', '৭', '৮', '৯' };

    private static string FormatStintDate(DateOnly? d, bool bangla)
    {
        if (d == null) return "";
        var s = d.Value.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
        if (!bangla) return s;
        var sb = new StringBuilder(s.Length);
        foreach (var ch in s)
            sb.Append(ch is >= '0' and <= '9' ? _bnDigits[ch - '0'] : ch);
        return sb.ToString();
    }

    private static List<string> ExpandUnitDurationColumns(IEnumerable<string> requested)
    {
        var result = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var key in requested)
        {
            var def = UnitDurationReportFieldRegistry.GetField(key);
            if (def == null) continue;
            if (def.UnderlyingFields != null)
            {
                foreach (var u in def.UnderlyingFields)
                {
                    if (seen.Add(u)) result.Add(u);
                }
            }
            if (seen.Add(def.FieldKey)) result.Add(def.FieldKey);
        }
        return result;
    }

    private static readonly Dictionary<string, PropertyInfo> _unitDurationPropCache =
        typeof(DynamicReportUnitDurationView)
            .GetProperties()
            .ToDictionary(p => p.Name, StringComparer.Ordinal);

    private static Dictionary<string, object> ProjectUnitDurationRow(
        DynamicReportUnitDurationView row,
        List<string> columnKeys)
    {
        var result = new Dictionary<string, object>(columnKeys.Count + 2);
        result["employeeId"]   = row.EmployeeID;
        result["memberTypeId"] = row.MemberTypeId;
        foreach (var key in columnKeys)
        {
            var def = UnitDurationReportFieldRegistry.GetField(key);
            if (def == null) continue;
            var displayProp = def.DisplayProperty ?? def.EntityProperty;
            if (string.IsNullOrEmpty(displayProp)) continue;
            if (_unitDurationPropCache.TryGetValue(displayProp, out var prop))
                result[key] = prop.GetValue(row);
            if (!string.IsNullOrEmpty(def.DisplayPropertyBN)
                && _unitDurationPropCache.TryGetValue(def.DisplayPropertyBN, out var propBN))
            {
                result[key + "BN"] = propBN.GetValue(row);
            }
        }
        return result;
    }

    // Instance (not static) — the rabRankEquivalent sentinel needs _db to
    // EXISTS against RankEquivalent.
    private IQueryable<DynamicReportUnitDurationView> ApplyUnitDurationCriterion(
        IQueryable<DynamicReportUnitDurationView> query,
        ReportFieldDefinition def,
        DynamicSearchCriterion c)
    {
        var prop = def.EntityProperty;
        switch (def.FieldType)
        {
            case ReportFieldType.Text when !string.IsNullOrWhiteSpace(c.TextValue):
                return prop switch
                {
                    "RABID"          => query.Where(v => v.RABID == c.TextValue),
                    "ServiceId"      => query.Where(v => v.ServiceId == c.TextValue),
                    "NID"            => query.Where(v => v.NID == c.TextValue || v.NIDOld == c.TextValue),
                    "NameEnglish"    => query.Where(v => v.NameEnglish != null && v.NameEnglish.Contains(c.TextValue)),
                    "NameBangla"     => query.Where(v => v.NameBangla != null && v.NameBangla.Contains(c.TextValue)),
                    "MobileNo"       => query.Where(v => v.MobileNo != null && v.MobileNo.Contains(c.TextValue)),
                    "Email"          => query.Where(v => v.Email != null && v.Email.Contains(c.TextValue)),
                    "BloodGroup"     => query.Where(v => v.BloodGroup != null && v.BloodGroup.Trim() == c.TextValue.Trim()),
                    "TradeRemarks"   => query.Where(v => v.TradeRemarks != null && v.TradeRemarks.Contains(c.TextValue)),
                    "PostingStatus"  => query.Where(v => v.PostingStatus == c.TextValue),
                    "RABUnit"        => query.Where(v => v.RABUnit != null && v.RABUnit.Contains(c.TextValue)),
                    "StintUnit"      => query.Where(v => v.StintUnit != null && v.StintUnit.Contains(c.TextValue)),
                    _ => query
                };

            case ReportFieldType.ExactId when c.IdValues != null && c.IdValues.Count > 0:
            {
                var ids = c.IdValues;
                return prop switch
                {
                    "CorpsId"               => query.Where(v => v.CorpsId != null && ids.Contains(v.CorpsId.Value)),
                    "TradeId"               => query.Where(v => v.TradeId != null && ids.Contains(v.TradeId.Value)),
                    "MotherOrganizationId"  => query.Where(v => v.MotherOrganizationId != null && ids.Contains(v.MotherOrganizationId.Value)),
                    "ArmyRankId"            => query.Where(v => v.ArmyRankId != null && ids.Contains(v.ArmyRankId.Value)),
                    "AppointmentId"         => query.Where(v => v.AppointmentId != null && ids.Contains(v.AppointmentId.Value)),
                    "MemberTypeId"          => query.Where(v => v.MemberTypeId != null && ids.Contains(v.MemberTypeId.Value)),
                    "MotherUnitId"          => query.Where(v => v.MotherUnitId != null && ids.Contains(v.MotherUnitId.Value)),
                    "RABUnitId"             => query.Where(v => v.RABUnitId != null && ids.Contains(v.RABUnitId.Value)),
                    "RABOrgNodeAny"         => query.Where(v => (v.RABUnitId != null && ids.Contains(v.RABUnitId.Value)) || (v.RABWingId != null && ids.Contains(v.RABWingId.Value)) || (v.RABBranchId != null && ids.Contains(v.RABBranchId.Value)) || (v.RABSubBranchId != null && ids.Contains(v.RABSubBranchId.Value)) || (v.RABSectionId != null && ids.Contains(v.RABSectionId.Value)) || (v.RABSubSectionId != null && ids.Contains(v.RABSubSectionId.Value))),
                    "OfficerTypeId"         => query.Where(v => v.OfficerTypeId != null && ids.Contains(v.OfficerTypeId.Value)),
                    // "Employee's ArmyRank is equivalent to ANY of the picked
                    // RAB rank tiers" — EXISTS against RankEquivalent.
                    "RabRankEquivalentMatchId" => query.Where(v =>
                        v.ArmyRankId != null
                        && _db.RankEquivalent.Any(r =>
                            ids.Contains(r.EquivalentNameID)
                            && r.MotherOrgRankId == v.ArmyRankId.Value)),
                    _ => query
                };
            }

            case ReportFieldType.ExactId when c.IdValue.HasValue && c.IdValue.Value > 0:
                return prop switch
                {
                    "PrefixId"              => query.Where(v => v.PrefixId == c.IdValue.Value),
                    "AppointmentId"         => query.Where(v => v.AppointmentId == c.IdValue.Value),
                    "MemberTypeId"          => query.Where(v => v.MemberTypeId == c.IdValue.Value),
                    "MotherOrganizationId"  => query.Where(v => v.MotherOrganizationId == c.IdValue.Value),
                    "ArmyRankId"            => query.Where(v => v.ArmyRankId == c.IdValue.Value),
                    "CorpsId"               => query.Where(v => v.CorpsId == c.IdValue.Value),
                    "TradeId"               => query.Where(v => v.TradeId == c.IdValue.Value),
                    "GenderId"              => query.Where(v => v.GenderId == c.IdValue.Value),
                    "MotherUnitId"          => query.Where(v => v.MotherUnitId == c.IdValue.Value),
                    "RABUnitId"             => query.Where(v => v.RABUnitId == c.IdValue.Value),
                    "RABOrgNodeAny"         => query.Where(v => v.RABUnitId == c.IdValue.Value || v.RABWingId == c.IdValue.Value || v.RABBranchId == c.IdValue.Value || v.RABSubBranchId == c.IdValue.Value || v.RABSectionId == c.IdValue.Value || v.RABSubSectionId == c.IdValue.Value),
                    "ReligionId"            => query.Where(v => v.ReligionId == c.IdValue.Value),
                    "MaritalStatusId"       => query.Where(v => v.MaritalStatusId == c.IdValue.Value),
                    "OfficerTypeId"         => query.Where(v => v.OfficerTypeId == c.IdValue.Value),
                    // Single-tier form of the multi-value case above.
                    "RabRankEquivalentMatchId" => query.Where(v =>
                        v.ArmyRankId != null
                        && _db.RankEquivalent.Any(r =>
                            r.EquivalentNameID == c.IdValue.Value
                            && r.MotherOrgRankId == v.ArmyRankId.Value)),
                    _ => query
                };

            case ReportFieldType.DateRange:
                if (c.DateFrom.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"              => query.Where(v => v.DOB              >= c.DateFrom.Value),
                        "DateOfCommission" => query.Where(v => v.DateOfCommission >= c.DateFrom.Value),
                        "JoiningDate"      => query.Where(v => v.JoiningDate      >= c.DateFrom.Value),
                        "StintServiceFrom" => query.Where(v => v.StintServiceFrom >= c.DateFrom.Value),
                        "StintServiceTo"   => query.Where(v => v.StintServiceTo   >= c.DateFrom.Value),
                        _ => query
                    };
                }
                if (c.DateTo.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"              => query.Where(v => v.DOB              <= c.DateTo.Value),
                        "DateOfCommission" => query.Where(v => v.DateOfCommission <= c.DateTo.Value),
                        "JoiningDate"      => query.Where(v => v.JoiningDate      <= c.DateTo.Value),
                        "StintServiceFrom" => query.Where(v => v.StintServiceFrom <= c.DateTo.Value),
                        "StintServiceTo"   => query.Where(v => v.StintServiceTo   <= c.DateTo.Value),
                        _ => query
                    };
                }
                return query;

            default:
                return query;
        }
    }

    /// <summary>
    /// RFTS-completion variant (one row per employee). Reuses
    /// <c>vw_DynamicReportEmployeeBase</c> + <see cref="ApplyEmployeeBaseCriterion"/>
    /// for the employee side, derives the Completed/NotCompleted membership from
    /// a course-filtered <c>RftsTraining</c> set, and injects the latest-course
    /// columns from the per-employee aggregate. Access scope is member-type only.
    /// </summary>
    public async Task<DynamicEmployeeReportRepoResult> RunRftsAsync(
        DynamicReportRequest request,
        List<int> allowedMemberTypeIds,
        CancellationToken cancellationToken = default)
    {
        var requested = request.Columns is { Count: > 0 }
            ? request.Columns
            : RftsReportFieldRegistry.GetDefaultVisible().Select(f => f.FieldKey).ToList();
        var effectiveColumns = ExpandRftsColumns(requested);

        // Three-way bucket, driven by EmployeeInfo.IsRFTSComplted — NOT derived from
        // RftsTraining records. The buckets partition the population exactly once:
        //   Completed     = Yes
        //   NotCompleted  = No, plus legacy NULL ("never set" — the member still owes it)
        //   NotApplicable = NotApplicable, its own list rather than padding the
        //                   NotCompleted action list with people who are exempt.
        var completionStatus = (request.RftsCompletionStatus ?? "").Trim();
        var wantNotCompleted = string.Equals(completionStatus, "NotCompleted", StringComparison.OrdinalIgnoreCase);
        var wantNotApplicable = string.Equals(completionStatus, "NotApplicable", StringComparison.OrdinalIgnoreCase);
        var wantCompleted = !wantNotCompleted && !wantNotApplicable;   // default

        var employees = _db.EmployeeInfo.AsNoTracking();
        var bucketEmpIds =
              wantNotCompleted  ? employees.Where(e => e.IsRFTSComplted == null || e.IsRFTSComplted == RftsStatus.No)
            : wantNotApplicable ? employees.Where(e => e.IsRFTSComplted == RftsStatus.NotApplicable)
            :                     employees.Where(e => e.IsRFTSComplted == RftsStatus.Yes);
        var bucketIdQuery = bucketEmpIds.Select(e => e.EmployeeID);

        // RftsTraining is still used only to populate the supplementary
        // latest-course columns (course no / dates / count), scoped by any
        // course-window filter the user supplied.
        var rftsBase = _db.RftsTraining.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(request.RftsCourseNo))
        {
            var courseNo = request.RftsCourseNo.Trim();
            rftsBase = rftsBase.Where(r => r.CourseNo == courseNo);
        }
        if (DateOnly.TryParse(request.RftsDateFrom, out var dFrom))
            rftsBase = rftsBase.Where(r => r.DateTo == null || r.DateTo >= dFrom);
        if (DateOnly.TryParse(request.RftsDateTo, out var dTo))
            rftsBase = rftsBase.Where(r => r.DateFrom == null || r.DateFrom <= dTo);

        var query = _db.VwDynamicReportEmployeeBase.AsNoTracking().AsQueryable();
        query = ApplyIdSearch(query, request.IdSearchText);

        // Posting status: empty default = exclude ex-members (serving +
        // supernumerary both kept); "All" disables; otherwise exact match.
        var postingStatus = (request.PostingStatusFilter ?? "").Trim();
        if (string.IsNullOrEmpty(postingStatus))
            query = query.Where(v => v.PostingStatus != "ExMember");
        else if (postingStatus == "Supernumerary")
            query = query.Where(v => v.PostingStatus == "Supernumerary" || v.PostingStatus == "Pending" || v.PostingStatus == "PendingForJoining");
        else if (!string.Equals(postingStatus, "All", StringComparison.OrdinalIgnoreCase))
            query = query.Where(v => v.PostingStatus == postingStatus);

        if (allowedMemberTypeIds is { Count: > 0 })
        {
            var mtIds = allowedMemberTypeIds;
            query = query.Where(v => v.MemberTypeId.HasValue && mtIds.Contains(v.MemberTypeId.Value));
        }

        // Completion membership — positive for every bucket, so the three lists
        // never overlap and nobody falls through.
        query = query.Where(v => bucketIdQuery.Contains(v.EmployeeID));

        if (request.Criteria != null)
        {
            foreach (var c in request.Criteria)
            {
                var def = RftsReportFieldRegistry.GetField(c.FieldKey);
                if (def == null || string.IsNullOrEmpty(def.EntityProperty)) continue;
                // Same view + same EntityProperty names as the employee-base
                // report, so the base criterion applier handles it.
                query = ApplyEmployeeBaseCriterion(query, def, c);
            }
        }

        var ordered = ApplyRftsOrder(query, request);

        var total = await query.CountAsync(cancellationToken);
        if (total == 0)
            return new DynamicEmployeeReportRepoResult { Items = new List<Dictionary<string, object>>(), TotalCount = 0, Columns = requested };

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));

        var rows = await ordered.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);

        // Latest-course aggregate for the page (Completed view only — neither the
        // NotCompleted nor the NotApplicable view reads it).
        var rftsByEmp = new Dictionary<int, (int Count, string LatestCourseNo, string LatestFrom, string LatestTo)>();
        if (wantCompleted)
        {
            var empIds = rows.Select(r => r.EmployeeID).ToList();
            var rftsList = await rftsBase
                .Where(r => empIds.Contains(r.EmployeeId))
                .Select(r => new { r.EmployeeId, r.CourseNo, r.DateFrom, r.DateTo })
                .ToListAsync(cancellationToken);
            foreach (var grp in rftsList.GroupBy(x => x.EmployeeId))
            {
                var latest = grp.OrderByDescending(x => x.DateTo).First();
                rftsByEmp[grp.Key] = (grp.Count(), latest.CourseNo, latest.DateFrom?.ToString("yyyy-MM-dd"), latest.DateTo?.ToString("yyyy-MM-dd"));
            }
        }

        var items = rows.Select(r => ProjectRftsRow(r, effectiveColumns, rftsByEmp)).ToList();
        if (request.Columns != null
            && request.Columns.Contains("rmks", StringComparer.OrdinalIgnoreCase)
            && items.Count > 0)
        {
            await EnrichAdditionalRemarksAsync(items, cancellationToken);
        }
        return new DynamicEmployeeReportRepoResult { Items = items, TotalCount = total, Columns = requested };
    }

    private static List<string> ExpandRftsColumns(IEnumerable<string> requested)
    {
        var result = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var key in requested)
        {
            var def = RftsReportFieldRegistry.GetField(key);
            if (def == null) continue;
            if (def.UnderlyingFields != null)
            {
                foreach (var u in def.UnderlyingFields)
                {
                    if (seen.Add(u)) result.Add(u);
                }
            }
            if (seen.Add(def.FieldKey)) result.Add(def.FieldKey);
        }
        return result;
    }

    private static Dictionary<string, object> ProjectRftsRow(
        DynamicReportEmployeeBaseView row,
        List<string> columnKeys,
        Dictionary<int, (int Count, string LatestCourseNo, string LatestFrom, string LatestTo)> rftsByEmp)
    {
        var result = new Dictionary<string, object>(columnKeys.Count + 2);
        result["employeeId"]   = row.EmployeeID;
        result["memberTypeId"] = row.MemberTypeId;
        rftsByEmp.TryGetValue(row.EmployeeID, out var agg);
        foreach (var key in columnKeys)
        {
            var def = RftsReportFieldRegistry.GetField(key);
            if (def == null) continue;
            // RFTS computed columns — injected from the per-employee aggregate.
            switch (key)
            {
                case "latestCourseNo":       result[key] = agg.LatestCourseNo; continue;
                case "latestCourseDateFrom": result[key] = agg.LatestFrom;     continue;
                case "latestCourseDateTo":   result[key] = agg.LatestTo;       continue;
                case "coursesCompleted":     result[key] = agg.Count;          continue;
            }
            var displayProp = def.DisplayProperty ?? def.EntityProperty;
            if (string.IsNullOrEmpty(displayProp)) continue;
            if (EmployeeBaseRowProjector.TryGetProperty(displayProp, out var prop))
                result[key] = prop.GetValue(row);
            if (!string.IsNullOrEmpty(def.DisplayPropertyBN)
                && EmployeeBaseRowProjector.TryGetProperty(def.DisplayPropertyBN, out var propBN))
            {
                result[key + "BN"] = propBN.GetValue(row);
            }
        }
        return result;
    }

    /// <summary>
    /// Course-cardinality variant. Mirrors <see cref="RunEmployeeBaseAsync"/>
    /// but projects from <c>vw_DynamicReportEmployeeCourse</c> (one row per
    /// employee × course) and resolves field definitions from
    /// <see cref="CourseReportFieldRegistry"/>.
    /// </summary>
    public async Task<DynamicEmployeeReportRepoResult> RunEmployeeCourseAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default)
    {
        var requested = request.Columns is { Count: > 0 }
            ? request.Columns
            : CourseReportFieldRegistry.GetDefaultVisible().Select(f => f.FieldKey).ToList();
        var effectiveColumns = ExpandCourseColumns(requested);

        var query = _db.VwDynamicReportEmployeeCourse.AsNoTracking().AsQueryable();

        var postingStatus = orgScopeRestricted ? "Servings" : request.PostingStatusFilter;
        if (!string.IsNullOrWhiteSpace(postingStatus))
        {
            if (postingStatus == "Supernumerary")
            {
                query = query.Where(v =>
                    v.PostingStatus == "Supernumerary"
                    || v.PostingStatus == "Pending"
                    || v.PostingStatus == "PendingForJoining");
            }
            else
            {
                query = query.Where(v => v.PostingStatus == postingStatus);
            }
        }

        if (allowedMemberTypeIds is { Count: > 0 })
        {
            var mtIds = allowedMemberTypeIds;
            query = query.Where(v => v.MemberTypeId.HasValue && mtIds.Contains(v.MemberTypeId.Value));
        }

        if (allowedEmployeeIds != null)
        {
            if (allowedEmployeeIds.Count == 0)
                query = query.Where(_ => false);
            else
                query = query.Where(v => allowedEmployeeIds.Contains(v.EmployeeID));
        }

        if (request.Criteria != null)
        {
            foreach (var c in request.Criteria)
            {
                var def = CourseReportFieldRegistry.GetField(c.FieldKey);
                if (def == null || string.IsNullOrEmpty(def.EntityProperty)) continue;
                query = ApplyEmployeeCourseCriterion(query, def, c);
            }
        }

        // Default order: Mother Org SortOrder → Rank SortOrder → ServiceId
        // → CourseDateFrom DESC → CourseId. Keep an employee's courses
        // grouped together and sorted most-recent-first within each
        // employee block.
        var ordered = ApplyEmployeeCourseOrder(query, request);

        var total = await query.CountAsync(cancellationToken);
        if (total == 0)
        {
            return new DynamicEmployeeReportRepoResult
            {
                Items = new List<Dictionary<string, object>>(),
                TotalCount = 0,
                Columns = requested,
            };
        }

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));

        var rows = await ordered.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);
        var items = rows.Select(r => ProjectEmployeeCourseRow(r, effectiveColumns)).ToList();
        return new DynamicEmployeeReportRepoResult
        {
            Items = items,
            TotalCount = total,
            Columns = requested,
        };
    }

    private static List<string> ExpandCourseColumns(IEnumerable<string> requested)
    {
        var result = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var key in requested)
        {
            var def = CourseReportFieldRegistry.GetField(key);
            if (def == null) continue;
            if (def.UnderlyingFields != null)
            {
                foreach (var u in def.UnderlyingFields)
                {
                    if (seen.Add(u)) result.Add(u);
                }
            }
            if (seen.Add(def.FieldKey)) result.Add(def.FieldKey);
        }
        return result;
    }

    private static readonly Dictionary<string, PropertyInfo> _employeeCoursePropCache =
        typeof(DynamicReportEmployeeCourseView)
            .GetProperties()
            .ToDictionary(p => p.Name, StringComparer.Ordinal);

    private static Dictionary<string, object> ProjectEmployeeCourseRow(
        DynamicReportEmployeeCourseView row,
        List<string> columnKeys)
    {
        var result = new Dictionary<string, object>(columnKeys.Count + 2);
        // Always emit row identity for client-side disambiguation and the
        // member-type permission check (see report-course's picker logic).
        // These are independent of the column selection.
        result["employeeId"]   = row.EmployeeID;
        result["memberTypeId"] = row.MemberTypeId;
        foreach (var key in columnKeys)
        {
            var def = CourseReportFieldRegistry.GetField(key);
            if (def == null) continue;
            var displayProp = def.DisplayProperty ?? def.EntityProperty;
            if (string.IsNullOrEmpty(displayProp)) continue;
            if (_employeeCoursePropCache.TryGetValue(displayProp, out var prop))
                result[key] = prop.GetValue(row);
            if (!string.IsNullOrEmpty(def.DisplayPropertyBN)
                && _employeeCoursePropCache.TryGetValue(def.DisplayPropertyBN, out var propBN))
            {
                result[key + "BN"] = propBN.GetValue(row);
            }
        }
        return result;
    }

    private static IQueryable<DynamicReportEmployeeCourseView> ApplyEmployeeCourseCriterion(
        IQueryable<DynamicReportEmployeeCourseView> query,
        ReportFieldDefinition def,
        DynamicSearchCriterion c)
    {
        var prop = def.EntityProperty;
        switch (def.FieldType)
        {
            case ReportFieldType.Text when !string.IsNullOrWhiteSpace(c.TextValue):
                return prop switch
                {
                    // Identifier fields are EXACT-match (see EmployeeBase variant
                    // for the rationale).
                    "RABID"               => query.Where(v => v.RABID == c.TextValue),
                    "ServiceId"           => query.Where(v => v.ServiceId == c.TextValue),
                    "NID"                 => query.Where(v => v.NID == c.TextValue || v.NIDOld == c.TextValue),
                    "NameEnglish"         => query.Where(v => v.NameEnglish != null && v.NameEnglish.Contains(c.TextValue)),
                    "NameBangla"          => query.Where(v => v.NameBangla != null && v.NameBangla.Contains(c.TextValue)),
                    "MobileNo"            => query.Where(v => v.MobileNo != null && v.MobileNo.Contains(c.TextValue)),
                    "Email"               => query.Where(v => v.Email != null && v.Email.Contains(c.TextValue)),
                    "BloodGroup"          => query.Where(v => v.BloodGroup != null && v.BloodGroup.Trim() == c.TextValue.Trim()),
                    "TradeRemarks"        => query.Where(v => v.TradeRemarks != null && v.TradeRemarks.Contains(c.TextValue)),
                    "PostingStatus"       => query.Where(v => v.PostingStatus == c.TextValue),
                    // Course-specific text columns
                    "CourseNo"            => query.Where(v => v.CourseNo != null && v.CourseNo.Contains(c.TextValue)),
                    "CourseAddress"       => query.Where(v => v.CourseAddress != null && v.CourseAddress.Contains(c.TextValue)),
                    "CourseResult"        => query.Where(v => v.CourseResult != null && v.CourseResult.Contains(c.TextValue)),
                    "CourseAuth"          => query.Where(v => v.CourseAuth != null && v.CourseAuth.Contains(c.TextValue)),
                    "CourseRemarks"       => query.Where(v => v.CourseRemarks != null && v.CourseRemarks.Contains(c.TextValue)),
                    _ => query
                };

            case ReportFieldType.ExactId when c.IdValue.HasValue && c.IdValue.Value > 0:
                return prop switch
                {
                    "PrefixId"              => query.Where(v => v.PrefixId == c.IdValue.Value),
                    "AppointmentId"         => query.Where(v => v.AppointmentId == c.IdValue.Value),
                    "MemberTypeId"          => query.Where(v => v.MemberTypeId == c.IdValue.Value),
                    "MotherOrganizationId"  => query.Where(v => v.MotherOrganizationId == c.IdValue.Value),
                    "ArmyRankId"            => query.Where(v => v.ArmyRankId == c.IdValue.Value),
                    "CorpsId"               => query.Where(v => v.CorpsId == c.IdValue.Value),
                    "TradeId"               => query.Where(v => v.TradeId == c.IdValue.Value),
                    "GenderId"              => query.Where(v => v.GenderId == c.IdValue.Value),
                    "MotherUnitId"          => query.Where(v => v.MotherUnitId == c.IdValue.Value),
                    "RABUnitId"             => query.Where(v => v.RABUnitId == c.IdValue.Value),
                    "ReligionId"            => query.Where(v => v.ReligionId == c.IdValue.Value),
                    "MaritalStatusId"       => query.Where(v => v.MaritalStatusId == c.IdValue.Value),
                    // Course-specific id columns
                    "CourseNameId"          => query.Where(v => v.CourseNameId == c.IdValue.Value),
                    "CourseTypeId"          => query.Where(v => v.CourseTypeId == c.IdValue.Value),
                    "TrainingInstituteId"   => query.Where(v => v.TrainingInstituteId == c.IdValue.Value),
                    "CountryId"             => query.Where(v => v.CountryId == c.IdValue.Value),
                    // Internal — re-loading courses for a specifically picked
                    // employee after the multi-member picker.
                    "EmployeeID"            => query.Where(v => v.EmployeeID == c.IdValue.Value),
                    _ => query
                };

            case ReportFieldType.DateRange:
                if (c.DateFrom.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"                            => query.Where(v => v.DOB              >= c.DateFrom.Value),
                        "DateOfCommission"               => query.Where(v => v.DateOfCommission >= c.DateFrom.Value),
                        "DateOfJoiningInServiceTraining" => query.Where(v => v.DateOfJoiningInServiceTraining >= c.DateFrom.Value),
                        "JoiningDate"                    => query.Where(v => v.JoiningDate      >= c.DateFrom.Value),
                        "RABServiceFrom"                 => query.Where(v => v.RABServiceFrom   >= c.DateFrom.Value),
                        "RABServiceTo"                   => query.Where(v => v.RABServiceTo     >= c.DateFrom.Value),
                        "CourseDateFrom"                 => query.Where(v => v.CourseDateFrom   >= c.DateFrom.Value),
                        "CourseDateTo"                   => query.Where(v => v.CourseDateTo     >= c.DateFrom.Value),
                        _ => query
                    };
                }
                if (c.DateTo.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"                            => query.Where(v => v.DOB              <= c.DateTo.Value),
                        "DateOfCommission"               => query.Where(v => v.DateOfCommission <= c.DateTo.Value),
                        "DateOfJoiningInServiceTraining" => query.Where(v => v.DateOfJoiningInServiceTraining <= c.DateTo.Value),
                        "JoiningDate"                    => query.Where(v => v.JoiningDate      <= c.DateTo.Value),
                        "RABServiceFrom"                 => query.Where(v => v.RABServiceFrom   <= c.DateTo.Value),
                        "RABServiceTo"                   => query.Where(v => v.RABServiceTo     <= c.DateTo.Value),
                        "CourseDateFrom"                 => query.Where(v => v.CourseDateFrom   <= c.DateTo.Value),
                        "CourseDateTo"                   => query.Where(v => v.CourseDateTo     <= c.DateTo.Value),
                        _ => query
                    };
                }
                return query;

            default:
                return query;
        }
    }

    /// <summary>
    /// Education-cardinality variant. Mirrors <see cref="RunEmployeeCourseAsync"/>
    /// but projects from <c>vw_DynamicReportEmployeeEducation</c> and resolves
    /// field definitions from <see cref="EducationReportFieldRegistry"/>.
    /// </summary>
    public async Task<DynamicEmployeeReportRepoResult> RunEmployeeEducationAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default)
    {
        var requested = request.Columns is { Count: > 0 }
            ? request.Columns
            : EducationReportFieldRegistry.GetDefaultVisible().Select(f => f.FieldKey).ToList();
        var effectiveColumns = ExpandEducationColumns(requested);

        var query = _db.VwDynamicReportEmployeeEducation.AsNoTracking().AsQueryable();

        var postingStatus = orgScopeRestricted ? "Servings" : request.PostingStatusFilter;
        if (!string.IsNullOrWhiteSpace(postingStatus))
        {
            if (postingStatus == "Supernumerary")
            {
                query = query.Where(v =>
                    v.PostingStatus == "Supernumerary"
                    || v.PostingStatus == "Pending"
                    || v.PostingStatus == "PendingForJoining");
            }
            else
            {
                query = query.Where(v => v.PostingStatus == postingStatus);
            }
        }

        if (allowedMemberTypeIds is { Count: > 0 })
        {
            var mtIds = allowedMemberTypeIds;
            query = query.Where(v => v.MemberTypeId.HasValue && mtIds.Contains(v.MemberTypeId.Value));
        }

        if (allowedEmployeeIds != null)
        {
            if (allowedEmployeeIds.Count == 0)
                query = query.Where(_ => false);
            else
                query = query.Where(v => allowedEmployeeIds.Contains(v.EmployeeID));
        }

        if (request.Criteria != null)
        {
            foreach (var c in request.Criteria)
            {
                var def = EducationReportFieldRegistry.GetField(c.FieldKey);
                if (def == null || string.IsNullOrEmpty(def.EntityProperty)) continue;
                query = ApplyEmployeeEducationCriterion(query, def, c);
            }
        }

        // Order: Mother Org SortOrder → Rank SortOrder → ServiceId →
        // PassingYear DESC → EducationId. Keep an employee's education
        // records grouped together; newest-first within each employee.
        var ordered = ApplyEmployeeEducationOrder(query, request);

        var total = await query.CountAsync(cancellationToken);
        if (total == 0)
        {
            return new DynamicEmployeeReportRepoResult
            {
                Items = new List<Dictionary<string, object>>(),
                TotalCount = 0,
                Columns = requested,
            };
        }

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));

        var rows = await ordered.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);
        var items = rows.Select(r => ProjectEmployeeEducationRow(r, effectiveColumns)).ToList();
        return new DynamicEmployeeReportRepoResult
        {
            Items = items,
            TotalCount = total,
            Columns = requested,
        };
    }

    private static List<string> ExpandEducationColumns(IEnumerable<string> requested)
    {
        var result = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var key in requested)
        {
            var def = EducationReportFieldRegistry.GetField(key);
            if (def == null) continue;
            if (def.UnderlyingFields != null)
            {
                foreach (var u in def.UnderlyingFields)
                {
                    if (seen.Add(u)) result.Add(u);
                }
            }
            if (seen.Add(def.FieldKey)) result.Add(def.FieldKey);
        }
        return result;
    }

    private static readonly Dictionary<string, PropertyInfo> _employeeEducationPropCache =
        typeof(DynamicReportEmployeeEducationView)
            .GetProperties()
            .ToDictionary(p => p.Name, StringComparer.Ordinal);

    private static Dictionary<string, object> ProjectEmployeeEducationRow(
        DynamicReportEmployeeEducationView row,
        List<string> columnKeys)
    {
        var result = new Dictionary<string, object>(columnKeys.Count + 2);
        // Same identity fields as the Course projector for client-side
        // grouping + member-type permission checks.
        result["employeeId"]   = row.EmployeeID;
        result["memberTypeId"] = row.MemberTypeId;
        foreach (var key in columnKeys)
        {
            var def = EducationReportFieldRegistry.GetField(key);
            if (def == null) continue;
            var displayProp = def.DisplayProperty ?? def.EntityProperty;
            if (string.IsNullOrEmpty(displayProp)) continue;
            if (_employeeEducationPropCache.TryGetValue(displayProp, out var prop))
                result[key] = prop.GetValue(row);
            if (!string.IsNullOrEmpty(def.DisplayPropertyBN)
                && _employeeEducationPropCache.TryGetValue(def.DisplayPropertyBN, out var propBN))
            {
                result[key + "BN"] = propBN.GetValue(row);
            }
        }
        return result;
    }

    private static IQueryable<DynamicReportEmployeeEducationView> ApplyEmployeeEducationCriterion(
        IQueryable<DynamicReportEmployeeEducationView> query,
        ReportFieldDefinition def,
        DynamicSearchCriterion c)
    {
        var prop = def.EntityProperty;
        switch (def.FieldType)
        {
            case ReportFieldType.Text when !string.IsNullOrWhiteSpace(c.TextValue):
                return prop switch
                {
                    "RABID"               => query.Where(v => v.RABID == c.TextValue),
                    "ServiceId"           => query.Where(v => v.ServiceId == c.TextValue),
                    "NID"                 => query.Where(v => v.NID == c.TextValue || v.NIDOld == c.TextValue),
                    "NameEnglish"         => query.Where(v => v.NameEnglish != null && v.NameEnglish.Contains(c.TextValue)),
                    "NameBangla"          => query.Where(v => v.NameBangla != null && v.NameBangla.Contains(c.TextValue)),
                    "MobileNo"            => query.Where(v => v.MobileNo != null && v.MobileNo.Contains(c.TextValue)),
                    "Email"               => query.Where(v => v.Email != null && v.Email.Contains(c.TextValue)),
                    "BloodGroup"          => query.Where(v => v.BloodGroup != null && v.BloodGroup.Trim() == c.TextValue.Trim()),
                    "TradeRemarks"        => query.Where(v => v.TradeRemarks != null && v.TradeRemarks.Contains(c.TextValue)),
                    "PostingStatus"       => query.Where(v => v.PostingStatus == c.TextValue),
                    // Education-specific text columns
                    "GradePoint"          => query.Where(v => v.GradePoint != null && v.GradePoint.Contains(c.TextValue)),
                    "EducationRemarks"    => query.Where(v => v.EducationRemarks != null && v.EducationRemarks.Contains(c.TextValue)),
                    _ => query
                };

            case ReportFieldType.ExactId when c.IdValue.HasValue && c.IdValue.Value > 0:
                return prop switch
                {
                    "PrefixId"              => query.Where(v => v.PrefixId == c.IdValue.Value),
                    "AppointmentId"         => query.Where(v => v.AppointmentId == c.IdValue.Value),
                    "MemberTypeId"          => query.Where(v => v.MemberTypeId == c.IdValue.Value),
                    "MotherOrganizationId"  => query.Where(v => v.MotherOrganizationId == c.IdValue.Value),
                    "ArmyRankId"            => query.Where(v => v.ArmyRankId == c.IdValue.Value),
                    "CorpsId"               => query.Where(v => v.CorpsId == c.IdValue.Value),
                    "TradeId"               => query.Where(v => v.TradeId == c.IdValue.Value),
                    "GenderId"              => query.Where(v => v.GenderId == c.IdValue.Value),
                    "MotherUnitId"          => query.Where(v => v.MotherUnitId == c.IdValue.Value),
                    "RABUnitId"             => query.Where(v => v.RABUnitId == c.IdValue.Value),
                    "ReligionId"            => query.Where(v => v.ReligionId == c.IdValue.Value),
                    "MaritalStatusId"       => query.Where(v => v.MaritalStatusId == c.IdValue.Value),
                    // Education-specific id columns
                    "ExamNameId"            => query.Where(v => v.ExamNameId == c.IdValue.Value),
                    "InstituteTypeId"       => query.Where(v => v.InstituteTypeId == c.IdValue.Value),
                    "InstituteNameId"       => query.Where(v => v.InstituteNameId == c.IdValue.Value),
                    "DepartmentNameId"      => query.Where(v => v.DepartmentNameId == c.IdValue.Value),
                    "SubjectNameId"         => query.Where(v => v.SubjectNameId == c.IdValue.Value),
                    "GradeId"               => query.Where(v => v.GradeId == c.IdValue.Value),
                    // Internal — picker → fetch handoff.
                    "EmployeeID"            => query.Where(v => v.EmployeeID == c.IdValue.Value),
                    _ => query
                };

            case ReportFieldType.DateRange:
                if (c.DateFrom.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"                            => query.Where(v => v.DOB              >= c.DateFrom.Value),
                        "DateOfCommission"               => query.Where(v => v.DateOfCommission >= c.DateFrom.Value),
                        "DateOfJoiningInServiceTraining" => query.Where(v => v.DateOfJoiningInServiceTraining >= c.DateFrom.Value),
                        "JoiningDate"                    => query.Where(v => v.JoiningDate      >= c.DateFrom.Value),
                        "RABServiceFrom"                 => query.Where(v => v.RABServiceFrom   >= c.DateFrom.Value),
                        "RABServiceTo"                   => query.Where(v => v.RABServiceTo     >= c.DateFrom.Value),
                        "EducationDateFrom"              => query.Where(v => v.EducationDateFrom>= c.DateFrom.Value),
                        "EducationDateTo"                => query.Where(v => v.EducationDateTo  >= c.DateFrom.Value),
                        _ => query
                    };
                }
                if (c.DateTo.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"                            => query.Where(v => v.DOB              <= c.DateTo.Value),
                        "DateOfCommission"               => query.Where(v => v.DateOfCommission <= c.DateTo.Value),
                        "DateOfJoiningInServiceTraining" => query.Where(v => v.DateOfJoiningInServiceTraining <= c.DateTo.Value),
                        "JoiningDate"                    => query.Where(v => v.JoiningDate      <= c.DateTo.Value),
                        "RABServiceFrom"                 => query.Where(v => v.RABServiceFrom   <= c.DateTo.Value),
                        "RABServiceTo"                   => query.Where(v => v.RABServiceTo     <= c.DateTo.Value),
                        "EducationDateFrom"              => query.Where(v => v.EducationDateFrom<= c.DateTo.Value),
                        "EducationDateTo"                => query.Where(v => v.EducationDateTo  <= c.DateTo.Value),
                        _ => query
                    };
                }
                return query;

            default:
                return query;
        }
    }

    /// <summary>
    /// Family-member-cardinality variant. Mirrors <see cref="RunAsync"/> but
    /// projects from <c>vw_DynamicReportFamilyMember</c> and resolves field
    /// definitions from <see cref="FamilyReportFieldRegistry"/> instead of
    /// <see cref="ReportFieldRegistry"/>.
    /// </summary>
    public async Task<DynamicEmployeeReportRepoResult> RunFamilyAsync(
        DynamicReportRequest request,
        List<int> allowedEmployeeIds,
        List<int> allowedMemberTypeIds,
        bool orgScopeRestricted,
        CancellationToken cancellationToken = default)
    {
        var requested = request.Columns is { Count: > 0 }
            ? request.Columns
            : FamilyReportFieldRegistry.GetDefaultVisible().Select(f => f.FieldKey).ToList();
        var effectiveColumns = ExpandFamilyColumns(requested);

        var query = _db.VwDynamicReportFamilyMember.AsNoTracking().AsQueryable();
        query = ApplyIdSearch(query, request.IdSearchText);

        // PostingStatus — same semantics as employee variant.
        var postingStatus = orgScopeRestricted ? "Servings" : request.PostingStatusFilter;
        if (!string.IsNullOrWhiteSpace(postingStatus))
        {
            if (postingStatus == "Supernumerary")
            {
                query = query.Where(v =>
                    v.PostingStatus == "Supernumerary"
                    || v.PostingStatus == "Pending"
                    || v.PostingStatus == "PendingForJoining");
            }
            else
            {
                query = query.Where(v => v.PostingStatus == postingStatus);
            }
        }

        if (allowedMemberTypeIds is { Count: > 0 })
        {
            var mtIds = allowedMemberTypeIds;
            query = query.Where(v => v.MemberTypeId.HasValue && mtIds.Contains(v.MemberTypeId.Value));
        }

        if (allowedEmployeeIds != null)
        {
            if (allowedEmployeeIds.Count == 0)
                query = query.Where(_ => false);
            else
                query = query.Where(v => allowedEmployeeIds.Contains(v.EmployeeID));
        }

        if (request.Criteria != null)
        {
            foreach (var c in request.Criteria)
            {
                var def = FamilyReportFieldRegistry.GetField(c.FieldKey);
                if (def == null || string.IsNullOrEmpty(def.EntityProperty)) continue;
                query = ApplyFamilyCriterion(query, def, c);
            }
        }

        // Default order: Mother Org SortOrder → Rank SortOrder → Corps
        // SortOrder → Trade SortOrder → ServiceId → Relation → FMID.
        // SortOrder follows the curated seniority hierarchy (raw FK Ids
        // would scatter rows in insert order). The last two keep family
        // members of the same employee grouped + stable across pages.
        var ordered = ApplyFamilyOrder(query, request);

        var total = await query.CountAsync(cancellationToken);
        if (total == 0)
        {
            return new DynamicEmployeeReportRepoResult
            {
                Items = new List<Dictionary<string, object>>(),
                TotalCount = 0,
                Columns = requested,
            };
        }

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));

        var rows = await ordered.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);
        var items = rows.Select(r => ProjectFamilyRow(r, effectiveColumns)).ToList();
        return new DynamicEmployeeReportRepoResult
        {
            Items = items,
            TotalCount = total,
            Columns = requested,
        };
    }

    private static List<string> ExpandFamilyColumns(IEnumerable<string> requested)
    {
        var result = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var key in requested)
        {
            var def = FamilyReportFieldRegistry.GetField(key);
            if (def == null) continue;
            if (def.UnderlyingFields != null)
            {
                foreach (var u in def.UnderlyingFields)
                {
                    if (seen.Add(u)) result.Add(u);
                }
            }
            if (seen.Add(def.FieldKey)) result.Add(def.FieldKey);
        }
        return result;
    }

    private static readonly Dictionary<string, PropertyInfo> _familyPropCache =
        typeof(DynamicReportFamilyMemberView)
            .GetProperties()
            .ToDictionary(p => p.Name, StringComparer.Ordinal);

    private static Dictionary<string, object> ProjectFamilyRow(
        DynamicReportFamilyMemberView row,
        List<string> columnKeys)
    {
        var result = new Dictionary<string, object>(columnKeys.Count);
        foreach (var key in columnKeys)
        {
            var def = FamilyReportFieldRegistry.GetField(key);
            if (def == null) continue;
            var displayProp = def.DisplayProperty ?? def.EntityProperty;
            if (string.IsNullOrEmpty(displayProp)) continue;
            if (_familyPropCache.TryGetValue(displayProp, out var prop))
                result[key] = prop.GetValue(row);
            if (!string.IsNullOrEmpty(def.DisplayPropertyBN)
                && _familyPropCache.TryGetValue(def.DisplayPropertyBN, out var propBN))
            {
                result[key + "BN"] = propBN.GetValue(row);
            }
        }
        return result;
    }

    private static IQueryable<DynamicReportFamilyMemberView> ApplyFamilyCriterion(
        IQueryable<DynamicReportFamilyMemberView> query,
        ReportFieldDefinition def,
        DynamicSearchCriterion c)
    {
        var prop = def.EntityProperty;
        switch (def.FieldType)
        {
            case ReportFieldType.Text when !string.IsNullOrWhiteSpace(c.TextValue):
                return prop switch
                {
                    "RABID"               => query.Where(v => v.RABID != null && v.RABID.Contains(c.TextValue)),
                    "ServiceId"           => query.Where(v => v.ServiceId != null && v.ServiceId.Contains(c.TextValue)),
                    "NameEnglish"         => query.Where(v => v.NameEnglish != null && v.NameEnglish.Contains(c.TextValue)),
                    "NameBangla"          => query.Where(v => v.NameBangla != null && v.NameBangla.Contains(c.TextValue)),
                    "NID"                 => query.Where(v => v.NID != null && v.NID.Contains(c.TextValue)),
                    "MobileNo"            => query.Where(v => v.MobileNo != null && v.MobileNo.Contains(c.TextValue)),
                    "Email"               => query.Where(v => v.Email != null && v.Email.Contains(c.TextValue)),
                    "BloodGroup"          => query.Where(v => v.BloodGroup != null && v.BloodGroup.Trim() == c.TextValue.Trim()),
                    "TradeRemarks"        => query.Where(v => v.TradeRemarks != null && v.TradeRemarks.Contains(c.TextValue)),
                    "PostingStatus"       => query.Where(v => v.PostingStatus == c.TextValue),
                    "FamilyMemberName"    => query.Where(v => v.FamilyMemberName != null && v.FamilyMemberName.Contains(c.TextValue)),
                    "OccupationDetails"   => query.Where(v => v.OccupationDetails != null && v.OccupationDetails.Contains(c.TextValue)),
                    "FamilyMemberNID"     => query.Where(v => v.FamilyMemberNID != null && v.FamilyMemberNID.Contains(c.TextValue)),
                    "FamilyMemberMobile"  => query.Where(v => v.FamilyMemberMobile != null && v.FamilyMemberMobile.Contains(c.TextValue)),
                    "FamilyMemberEmail"   => query.Where(v => v.FamilyMemberEmail != null && v.FamilyMemberEmail.Contains(c.TextValue)),
                    _ => query
                };

            // Multi-value: the org/rank multi-selects (Mother Org, Member Type,
            // Rank, Corps, Trade, Appointment, Last Unit, RAB Unit) and the
            // cascading org-tree filter all send their picked ids as IdValues —
            // match the row's FK against the list. Checked BEFORE the
            // single-value case so IdValues wins when both are set. Mirrors
            // ApplyEmployeeBaseCriterion so this report filters the same way as
            // the per-employee report.
            case ReportFieldType.ExactId when c.IdValues != null && c.IdValues.Count > 0:
            {
                var ids = c.IdValues;
                return prop switch
                {
                    "MotherOrganizationId"  => query.Where(v => v.MotherOrganizationId != null && ids.Contains(v.MotherOrganizationId.Value)),
                    "MemberTypeId"          => query.Where(v => v.MemberTypeId != null && ids.Contains(v.MemberTypeId.Value)),
                    "ArmyRankId"            => query.Where(v => v.ArmyRankId != null && ids.Contains(v.ArmyRankId.Value)),
                    "CorpsId"               => query.Where(v => v.CorpsId != null && ids.Contains(v.CorpsId.Value)),
                    "TradeId"               => query.Where(v => v.TradeId != null && ids.Contains(v.TradeId.Value)),
                    "AppointmentId"         => query.Where(v => v.AppointmentId != null && ids.Contains(v.AppointmentId.Value)),
                    "MotherUnitId"          => query.Where(v => v.MotherUnitId != null && ids.Contains(v.MotherUnitId.Value)),
                    "RABUnitId"             => query.Where(v => v.RABUnitId != null && ids.Contains(v.RABUnitId.Value)),
                    // Cascading org-tree node — match the picked node id against
                    // any of the six placement levels (ids are globally unique).
                    "RABOrgNodeAny"         => query.Where(v =>
                        (v.RABUnitId != null && ids.Contains(v.RABUnitId.Value))
                        || (v.RABWingId != null && ids.Contains(v.RABWingId.Value))
                        || (v.RABBranchId != null && ids.Contains(v.RABBranchId.Value))
                        || (v.RABSubBranchId != null && ids.Contains(v.RABSubBranchId.Value))
                        || (v.RABSectionId != null && ids.Contains(v.RABSectionId.Value))
                        || (v.RABSubSectionId != null && ids.Contains(v.RABSubSectionId.Value))),
                    _ => query
                };
            }

            case ReportFieldType.ExactId when c.IdValue.HasValue && c.IdValue.Value > 0:
                return prop switch
                {
                    "PrefixId"              => query.Where(v => v.PrefixId == c.IdValue.Value),
                    "AppointmentId"         => query.Where(v => v.AppointmentId == c.IdValue.Value),
                    "MemberTypeId"          => query.Where(v => v.MemberTypeId == c.IdValue.Value),
                    "MotherOrganizationId"  => query.Where(v => v.MotherOrganizationId == c.IdValue.Value),
                    "ArmyRankId"            => query.Where(v => v.ArmyRankId == c.IdValue.Value),
                    "CorpsId"               => query.Where(v => v.CorpsId == c.IdValue.Value),
                    "TradeId"               => query.Where(v => v.TradeId == c.IdValue.Value),
                    "GenderId"              => query.Where(v => v.GenderId == c.IdValue.Value),
                    "MotherUnitId"          => query.Where(v => v.MotherUnitId == c.IdValue.Value),
                    "RABUnitId"             => query.Where(v => v.RABUnitId == c.IdValue.Value),
                    "ReligionId"            => query.Where(v => v.ReligionId == c.IdValue.Value),
                    "MaritalStatusId"       => query.Where(v => v.MaritalStatusId == c.IdValue.Value),
                    "RelationId"            => query.Where(v => v.RelationId == c.IdValue.Value),
                    "OccupationId"          => query.Where(v => v.OccupationId == c.IdValue.Value),
                    _ => query
                };

            case ReportFieldType.DateRange:
                if (c.DateFrom.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"                            => query.Where(v => v.DOB              >= c.DateFrom.Value),
                        "DateOfCommission"               => query.Where(v => v.DateOfCommission >= c.DateFrom.Value),
                        "DateOfJoiningInServiceTraining" => query.Where(v => v.DateOfJoiningInServiceTraining >= c.DateFrom.Value),
                        "JoiningDate"                    => query.Where(v => v.JoiningDate      >= c.DateFrom.Value),
                        "RABServiceFrom"                 => query.Where(v => v.RABServiceFrom   >= c.DateFrom.Value),
                        "RABServiceTo"                   => query.Where(v => v.RABServiceTo     >= c.DateFrom.Value),
                        "FamilyMemberDOB"                => query.Where(v => v.FamilyMemberDOB  >= c.DateFrom.Value),
                        _ => query
                    };
                }
                if (c.DateTo.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"                            => query.Where(v => v.DOB              <= c.DateTo.Value),
                        "DateOfCommission"               => query.Where(v => v.DateOfCommission <= c.DateTo.Value),
                        "DateOfJoiningInServiceTraining" => query.Where(v => v.DateOfJoiningInServiceTraining <= c.DateTo.Value),
                        "JoiningDate"                    => query.Where(v => v.JoiningDate      <= c.DateTo.Value),
                        "RABServiceFrom"                 => query.Where(v => v.RABServiceFrom   <= c.DateTo.Value),
                        "RABServiceTo"                   => query.Where(v => v.RABServiceTo     <= c.DateTo.Value),
                        "FamilyMemberDOB"                => query.Where(v => v.FamilyMemberDOB  <= c.DateTo.Value),
                        _ => query
                    };
                }
                return query;

            default:
                return query;
        }
    }

    // ── Column expansion + projection ──────────────────────────────────────

    private static List<string> ExpandColumns(IEnumerable<string> requested)
    {
        var result = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var key in requested)
        {
            var def = ReportFieldRegistry.GetField(key);
            if (def == null) continue;
            if (def.UnderlyingFields != null)
            {
                foreach (var u in def.UnderlyingFields)
                {
                    if (seen.Add(u)) result.Add(u);
                }
            }
            if (seen.Add(def.FieldKey)) result.Add(def.FieldKey);
        }
        return result;
    }

    private static readonly Dictionary<string, PropertyInfo> _propCache =
        typeof(DynamicReportEmployeeView)
            .GetProperties()
            .ToDictionary(p => p.Name, StringComparer.Ordinal);

    private static Dictionary<string, object> ProjectRow(
        DynamicReportEmployeeView row,
        List<string> columnKeys)
    {
        var result = new Dictionary<string, object>(columnKeys.Count + 1);
        // Always emit row identity so per-employee enrichment (e.g. remarks)
        // can map back regardless of which columns were requested.
        result["employeeId"] = row.EmployeeID;
        foreach (var key in columnKeys)
        {
            var def = ReportFieldRegistry.GetField(key);
            if (def == null) continue;

            // Display value — for coded fields this is the resolved name
            // column (e.g. "ArmyRank"), not the FK Id used for WHERE clauses.
            // Falls back to EntityProperty for plain/date fields where they're
            // the same column.
            var displayProp = def.DisplayProperty ?? def.EntityProperty;
            if (string.IsNullOrEmpty(displayProp)) continue;  // composite/synthetic
            if (_propCache.TryGetValue(displayProp, out var prop))
                result[key] = prop.GetValue(row);

            // BN counterpart — emitted as `{fieldKey}BN` so the frontend's
            // codeValue(en, bn) fallback works in Bangla mode for coded
            // fields like Rank, Corps, Trade that the view resolves both ways.
            if (!string.IsNullOrEmpty(def.DisplayPropertyBN)
                && _propCache.TryGetValue(def.DisplayPropertyBN, out var propBN))
            {
                result[key + "BN"] = propBN.GetValue(row);
            }
        }
        return result;
    }

    // ── Sort + Filter ──────────────────────────────────────────────────────

    // Instance method (not static) — the SortOrder subqueries hit MotherOrg
    // and CommonCode through _db, so the method needs the EF context handle.
    private IQueryable<DynamicReportEmployeeView> ApplySort(
        IQueryable<DynamicReportEmployeeView> query,
        DynamicReportRequest request)
    {
        // Default order — Mother Org SortOrder → Rank SortOrder → Corps
        // SortOrder → Trade SortOrder → ServiceId → RowKey (stable tie-
        // break, especially important now that each employee may appear
        // once per address row).
        IOrderedQueryable<DynamicReportEmployeeView> ordered = ApplyMemberSeniority(query, request)
            .ThenBy(v => v.ServiceId)
            .ThenBy(v => v.RowKey);

        // User overrides — applied on TOP of the default by re-ordering. For
        // MVP we accept only one override (most reports never need more).
        if (request.Sort is { Count: > 0 })
        {
            var s = request.Sort[0];
            var def = ReportFieldRegistry.GetField(s.FieldKey);
            if (def != null && !string.IsNullOrEmpty(def.EntityProperty)
                && _propCache.ContainsKey(def.EntityProperty))
            {
                var prop = def.EntityProperty;
                var desc = string.Equals(s.Direction, "desc", StringComparison.OrdinalIgnoreCase);
                ordered = ApplyOrderBy(query, prop, desc).ThenBy(v => v.RowKey);
            }
        }

        return ordered;
    }

    /// <summary>Order-by switch on the entity property name. Limited to the
    /// columns most likely to be a user-driven sort; extend as needed.</summary>
    private static IOrderedQueryable<DynamicReportEmployeeView> ApplyOrderBy(
        IQueryable<DynamicReportEmployeeView> query, string prop, bool desc)
    {
        return (prop, desc) switch
        {
            ("ServiceId",        false) => query.OrderBy (v => v.ServiceId),
            ("ServiceId",        true)  => query.OrderByDescending(v => v.ServiceId),
            ("RABID",            false) => query.OrderBy (v => v.RABID),
            ("RABID",            true)  => query.OrderByDescending(v => v.RABID),
            ("NameEnglish",      false) => query.OrderBy (v => v.NameEnglish),
            ("NameEnglish",      true)  => query.OrderByDescending(v => v.NameEnglish),
            ("ArmyRankId",       false) => query.OrderBy (v => v.ArmyRankId),
            ("ArmyRankId",       true)  => query.OrderByDescending(v => v.ArmyRankId),
            ("CorpsId",          false) => query.OrderBy (v => v.CorpsId),
            ("CorpsId",          true)  => query.OrderByDescending(v => v.CorpsId),
            ("TradeId",          false) => query.OrderBy (v => v.TradeId),
            ("TradeId",          true)  => query.OrderByDescending(v => v.TradeId),
            ("MotherOrganizationId", false) => query.OrderBy (v => v.MotherOrganizationId),
            ("MotherOrganizationId", true)  => query.OrderByDescending(v => v.MotherOrganizationId),
            ("DOB",              false) => query.OrderBy (v => v.DOB),
            ("DOB",              true)  => query.OrderByDescending(v => v.DOB),
            ("JoiningDate",      false) => query.OrderBy (v => v.JoiningDate),
            ("JoiningDate",      true)  => query.OrderByDescending(v => v.JoiningDate),
            ("RABServiceFrom",   false) => query.OrderBy (v => v.RABServiceFrom),
            ("RABServiceFrom",   true)  => query.OrderByDescending(v => v.RABServiceFrom),
            _                           => query.OrderBy (v => v.RowKey),  // fallback
        };
    }

    private static IQueryable<DynamicReportEmployeeView> ApplyCriterion(
        IQueryable<DynamicReportEmployeeView> query,
        ReportFieldDefinition def,
        DynamicSearchCriterion c)
    {
        var prop = def.EntityProperty;
        switch (def.FieldType)
        {
            case ReportFieldType.Text when !string.IsNullOrWhiteSpace(c.TextValue):
                return prop switch
                {
                    "RABID"        => query.Where(v => v.RABID != null && v.RABID.Contains(c.TextValue)),
                    "ServiceId"    => query.Where(v => v.ServiceId != null && v.ServiceId.Contains(c.TextValue)),
                    "NameEnglish"  => query.Where(v => v.NameEnglish != null && v.NameEnglish.Contains(c.TextValue)),
                    "NameBangla"   => query.Where(v => v.NameBangla != null && v.NameBangla.Contains(c.TextValue)),
                    "NID"          => query.Where(v => v.NID != null && v.NID.Contains(c.TextValue)),
                    "MobileNo"     => query.Where(v => v.MobileNo != null && v.MobileNo.Contains(c.TextValue)),
                    "Email"        => query.Where(v => v.Email != null && v.Email.Contains(c.TextValue)),
                    "BloodGroup"   => query.Where(v => v.BloodGroup != null && v.BloodGroup.Trim() == c.TextValue.Trim()),
                    "TradeRemarks" => query.Where(v => v.TradeRemarks != null && v.TradeRemarks.Contains(c.TextValue)),
                    "LocationType" => query.Where(v => v.LocationType == c.TextValue),
                    "PostingStatus"=> query.Where(v => v.PostingStatus == c.TextValue),
                    _ => query
                };

            // Multi-value: the org/rank multi-selects (Mother Org, Member Type,
            // Rank, Corps, Trade, Appointment, Last Unit, RAB Unit) and the
            // cascading org-tree filter all send their picked ids as IdValues —
            // match the row's FK against the list. Checked BEFORE the
            // single-value case so IdValues wins when both are set. Mirrors
            // ApplyEmployeeBaseCriterion so this report filters the same way as
            // the per-employee report.
            case ReportFieldType.ExactId when c.IdValues != null && c.IdValues.Count > 0:
            {
                var ids = c.IdValues;
                return prop switch
                {
                    "MotherOrganizationId"  => query.Where(v => v.MotherOrganizationId != null && ids.Contains(v.MotherOrganizationId.Value)),
                    "MemberTypeId"          => query.Where(v => v.MemberTypeId != null && ids.Contains(v.MemberTypeId.Value)),
                    "ArmyRankId"            => query.Where(v => v.ArmyRankId != null && ids.Contains(v.ArmyRankId.Value)),
                    "CorpsId"               => query.Where(v => v.CorpsId != null && ids.Contains(v.CorpsId.Value)),
                    "TradeId"               => query.Where(v => v.TradeId != null && ids.Contains(v.TradeId.Value)),
                    "AppointmentId"         => query.Where(v => v.AppointmentId != null && ids.Contains(v.AppointmentId.Value)),
                    "MotherUnitId"          => query.Where(v => v.MotherUnitId != null && ids.Contains(v.MotherUnitId.Value)),
                    "RABUnitId"             => query.Where(v => v.RABUnitId != null && ids.Contains(v.RABUnitId.Value)),
                    // Cascading org-tree node — match the picked node id against
                    // any of the six placement levels (ids are globally unique).
                    "RABOrgNodeAny"         => query.Where(v =>
                        (v.RABUnitId != null && ids.Contains(v.RABUnitId.Value))
                        || (v.RABWingId != null && ids.Contains(v.RABWingId.Value))
                        || (v.RABBranchId != null && ids.Contains(v.RABBranchId.Value))
                        || (v.RABSubBranchId != null && ids.Contains(v.RABSubBranchId.Value))
                        || (v.RABSectionId != null && ids.Contains(v.RABSectionId.Value))
                        || (v.RABSubSectionId != null && ids.Contains(v.RABSubSectionId.Value))),
                    _ => query
                };
            }

            case ReportFieldType.ExactId when c.IdValue.HasValue && c.IdValue.Value > 0:
                return prop switch
                {
                    "PrefixId"              => query.Where(v => v.PrefixId == c.IdValue.Value),
                    "AppointmentId"         => query.Where(v => v.AppointmentId == c.IdValue.Value),
                    "MemberTypeId"          => query.Where(v => v.MemberTypeId == c.IdValue.Value),
                    "MotherOrganizationId"  => query.Where(v => v.MotherOrganizationId == c.IdValue.Value),
                    "ArmyRankId"            => query.Where(v => v.ArmyRankId == c.IdValue.Value),
                    "CorpsId"               => query.Where(v => v.CorpsId == c.IdValue.Value),
                    "TradeId"               => query.Where(v => v.TradeId == c.IdValue.Value),
                    "GenderId"              => query.Where(v => v.GenderId == c.IdValue.Value),
                    "MotherUnitId"          => query.Where(v => v.MotherUnitId == c.IdValue.Value),
                    "RABUnitId"             => query.Where(v => v.RABUnitId == c.IdValue.Value),
                    "ReligionId"            => query.Where(v => v.ReligionId == c.IdValue.Value),
                    "MaritalStatusId"       => query.Where(v => v.MaritalStatusId == c.IdValue.Value),
                    "DivisionId"            => query.Where(v => v.DivisionId == c.IdValue.Value),
                    "DistrictId"            => query.Where(v => v.DistrictId == c.IdValue.Value),
                    "UpazilaId"             => query.Where(v => v.UpazilaId == c.IdValue.Value),
                    "PostOfficeId"          => query.Where(v => v.PostOfficeId == c.IdValue.Value),
                    _ => query
                };

            case ReportFieldType.DateRange:
                if (c.DateFrom.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"                            => query.Where(v => v.DOB              >= c.DateFrom.Value),
                        "DateOfCommission"               => query.Where(v => v.DateOfCommission >= c.DateFrom.Value),
                        "DateOfJoiningInServiceTraining" => query.Where(v => v.DateOfJoiningInServiceTraining >= c.DateFrom.Value),
                        "JoiningDate"                    => query.Where(v => v.JoiningDate      >= c.DateFrom.Value),
                        "RABServiceFrom"                 => query.Where(v => v.RABServiceFrom   >= c.DateFrom.Value),
                        "RABServiceTo"                   => query.Where(v => v.RABServiceTo     >= c.DateFrom.Value),
                        _ => query
                    };
                }
                if (c.DateTo.HasValue)
                {
                    query = prop switch
                    {
                        "DOB"                            => query.Where(v => v.DOB              <= c.DateTo.Value),
                        "DateOfCommission"               => query.Where(v => v.DateOfCommission <= c.DateTo.Value),
                        "DateOfJoiningInServiceTraining" => query.Where(v => v.DateOfJoiningInServiceTraining <= c.DateTo.Value),
                        "JoiningDate"                    => query.Where(v => v.JoiningDate      <= c.DateTo.Value),
                        "RABServiceFrom"                 => query.Where(v => v.RABServiceFrom   <= c.DateTo.Value),
                        "RABServiceTo"                   => query.Where(v => v.RABServiceTo     <= c.DateTo.Value),
                        _ => query
                    };
                }
                return query;

            default:
                return query;
        }
    }
}
