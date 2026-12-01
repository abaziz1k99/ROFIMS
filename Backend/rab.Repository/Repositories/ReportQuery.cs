using System;
using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Repositories;

public class ReportQuery : IReportQuery
{
    private readonly Entity _db;
    private readonly IIdentityUserRabUnitAccessQuery _rabAccessQuery;
    private readonly IIdentityUserMemberTypeAccessQuery _memberTypeAccessQuery;

    private static readonly string[] SupernumeraryStatuses = new[] { "Supernumerary", "Pending", "PendingForJoining" };
    private Microsoft.Data.SqlClient.SqlParameter OrganizationParameter() => new("@OrganizationIds", System.Data.SqlDbType.NVarChar, -1)
    {
        Value = _db.OrganizationScopeRestricted ? string.Join(",", _db.AllowedOrganizationIds) : DBNull.Value
    };

    public ReportQuery(
        Entity db,
        IIdentityUserRabUnitAccessQuery rabAccessQuery,
        IIdentityUserMemberTypeAccessQuery memberTypeAccessQuery)
    {
        _db = db;
        _rabAccessQuery = rabAccessQuery;
        _memberTypeAccessQuery = memberTypeAccessQuery;
    }

    /// <summary>
    /// Bundle of access lists + UI scope chip that every employee-row report
    /// resolves up-front. <see cref="AllowedEmployeeIds"/> / <see cref="AllowedMemberTypeIds"/>
    /// drive the SQL filter; <see cref="Scope"/> is echoed back to the FE for
    /// the chip + status-filter lock.
    /// </summary>
    private sealed record ReportScopeContext(
        List<int>? AllowedEmployeeIds,
        List<int>? AllowedMemberTypeIds,
        ReportAccessibleScope Scope);

    /// <summary>
    /// Resolves the caller's RAB-Unit and Member-Type access into:
    ///  - The set of EmployeeIDs they can see (null = unrestricted on org-tree axis)
    ///  - The set of Member-Type CodeIds they can see (null = unrestricted)
    ///  - A FE-facing scope snapshot (display names + the OrgScopeRestricted flag)
    ///
    /// When org-scope is restricted, callers should also force PostingStatus = "Servings"
    /// since only currently-serving members carry a RAB placement to scope against.
    /// </summary>
    private async Task<ReportScopeContext> ResolveReportScopeAsync(string? currentUserId, CancellationToken ct)
    {
        // Background report generation must resolve the initiating user's current grants too.
        if (!string.IsNullOrWhiteSpace(currentUserId) && _db.OrganizationScope.UserId != currentUserId)
            await _db.LoadOrganizationScopeAsync(currentUserId, ct);
        var scope = new ReportAccessibleScope();
        scope.OrganizationScopeRestricted = _db.OrganizationScopeRestricted;
        if (scope.OrganizationScopeRestricted)
        {
            var organizations = await _db.MotherOrg.AsNoTracking().Where(o => _db.AllowedOrganizationIds.Contains(o.OrgId))
                .OrderBy(o => o.SortOrder).Select(o => new { o.OrgNameEN, o.OrgNameBN }).ToListAsync(ct);
            scope.OrganizationNames = organizations.Select(o => o.OrgNameEN).ToList();
            scope.OrganizationNamesBN = organizations.Select(o => o.OrgNameBN).ToList();
        }
        if (string.IsNullOrWhiteSpace(currentUserId))
            return new ReportScopeContext(null, null, scope);

        // Raw picks drive the chip — show what the admin actually selected, NOT
        // the descendant closure (which would dump every child node into the UI).
        var rawPicks = await _rabAccessQuery.GetRabUnitIdsByUserIdAsync(currentUserId);
        var closure = await _rabAccessQuery.GetAccessibleOrgNodeIdsAsync(currentUserId);
        var memberTypeIds = await _memberTypeAccessQuery.GetMemberTypeIdsByUserIdAsync(currentUserId);

        // Member-types: empty = unrestricted; all-active-selected = also unrestricted.
        List<int>? allowedMemberTypeIds = null;
        if (memberTypeIds is { Count: > 0 })
        {
            var activeMemberTypeCount = await _db.CommonCode
                .AsNoTracking()
                .CountAsync(c => c.CodeType == "EmployeeType" && c.Status == true, ct);
            if (memberTypeIds.Count < activeMemberTypeCount)
                allowedMemberTypeIds = memberTypeIds;
        }

        bool orgRestricted = closure is { Count: > 0 };
        scope.OrgScopeRestricted = orgRestricted;

        if (orgRestricted && rawPicks is { Count: > 0 })
        {
            var unitMeta = await _db.CommonCode
                .AsNoTracking()
                .Where(c => rawPicks.Contains(c.CodeId))
                .OrderBy(c => c.SortOrder ?? int.MaxValue)
                .ThenBy(c => c.CodeValueEN)
                .Select(c => new { c.CodeValueEN, c.CodeValueBN })
                .ToListAsync(ct);
            scope.RabUnitNames   = unitMeta.Select(x => x.CodeValueEN ?? string.Empty).ToList();
            scope.RabUnitNamesBN = unitMeta.Select(x => x.CodeValueBN ?? string.Empty).ToList();
        }

        if (allowedMemberTypeIds != null)
        {
            var mtMeta = await _db.CommonCode
                .AsNoTracking()
                .Where(c => allowedMemberTypeIds.Contains(c.CodeId))
                .OrderBy(c => c.SortOrder ?? int.MaxValue)
                .ThenBy(c => c.CodeValueEN)
                .Select(c => new { c.CodeValueEN, c.CodeValueBN })
                .ToListAsync(ct);
            scope.MemberTypeNames   = mtMeta.Select(x => x.CodeValueEN ?? string.Empty).ToList();
            scope.MemberTypeNamesBN = mtMeta.Select(x => x.CodeValueBN ?? string.Empty).ToList();
        }

        // Resolve EmployeeIDs in scope via currently-active PreviousRABServiceInfo,
        // OR-chaining across every hierarchy field. A null result means the caller
        // is unrestricted on the org axis; an empty list means restricted but
        // nobody matches (callers should short-circuit to zero rows).
        List<int>? allowedEmployeeIds = null;
        if (orgRestricted)
        {
            allowedEmployeeIds = await _db.PreviousRABServiceInfo
                .AsNoTracking()
                .Where(p => p.IsCurrentlyActive
                            && (
                                   (p.RABSubSectionCodeId != null && closure.Contains(p.RABSubSectionCodeId.Value))
                                || (p.RABSectionCodeId    != null && closure.Contains(p.RABSectionCodeId.Value))
                                || (p.RABSubBranchCodeId  != null && closure.Contains(p.RABSubBranchCodeId.Value))
                                || (p.RABBranchCodeId     != null && closure.Contains(p.RABBranchCodeId.Value))
                                || (p.RABWingCodeId       != null && closure.Contains(p.RABWingCodeId.Value))
                                || (p.RABUnitCodeId       != null && closure.Contains(p.RABUnitCodeId.Value))
                               ))
                .Select(p => p.EmployeeID)
                .Distinct()
                .ToListAsync(ct);
        }

        return new ReportScopeContext(allowedEmployeeIds, allowedMemberTypeIds, scope);
    }

    /// <summary>
    /// Public wrapper used by the /GetMyReportAccessScope endpoint — exposes
    /// the private <see cref="ResolveReportScopeAsync"/> as a scope-only query.
    /// </summary>
    public async Task<ReportAccessibleScope> GetMyReportAccessScopeAsync(
        string? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var ctx = await ResolveReportScopeAsync(currentUserId, cancellationToken);
        return ctx.Scope;
    }

    /// <summary>
    /// Returns EmployeeIDs filtered by PostingStatus. "Supernumerary" includes Pending and PendingForJoining.
    /// </summary>
    private IQueryable<int> GetEmployeeIdsByPostingStatus(string postingStatus)
    {
        if (postingStatus == "Supernumerary")
            return _db.EmployeeInfo.Where(e => SupernumeraryStatuses.Contains(e.PostingStatus)).Select(e => e.EmployeeID);
        return _db.EmployeeInfo.Where(e => e.PostingStatus == postingStatus).Select(e => e.EmployeeID);
    }

    public async Task<ScopedReportResult<MemberAppointmentReportRow>> GetMemberAppointmentReportAsync(
        MemberAppointmentReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var scopeCtx = await ResolveReportScopeAsync(currentUserId, cancellationToken);
        // Org-restricted callers can only see currently-serving members
        // (only Servings carries a RAB placement). Override regardless of UI.
        if (scopeCtx.Scope.OrgScopeRestricted)
            request.PostingStatus = "Servings";

        var q = _db.VwReportMemberAppointment.AsNoTracking();

        if (request.OrgId.HasValue && request.OrgId.Value > 0)
            q = q.Where(v => v.OrgId == request.OrgId.Value);
        if (request.RankId.HasValue && request.RankId.Value > 0)
            q = q.Where(v => v.RankId == request.RankId.Value);
        if (request.TradeId.HasValue && request.TradeId.Value > 0)
            q = q.Where(v => v.TradeId == request.TradeId.Value);
        if (!string.IsNullOrWhiteSpace(request.PostingStatus))
        {
            var empIds = GetEmployeeIdsByPostingStatus(request.PostingStatus);
            q = q.Where(v => empIds.Contains(v.EmployeeID));
        }
        if (DateOnly.TryParse(request.JoiningDateFrom, out var from))
            q = q.Where(v => v.JoiningDate != null && v.JoiningDate.Value >= from);
        if (DateOnly.TryParse(request.JoiningDateTo, out var to))
            q = q.Where(v => v.JoiningDate != null && v.JoiningDate.Value <= to);

        // AppointmentCategory pick from the parent employee-reports dropdown.
        // The view doesn't expose Appointment, so we filter via EmployeeInfo.
        if (request.CommonCodeId.HasValue && request.CommonCodeId.Value > 0)
        {
            var appointmentId = request.CommonCodeId.Value;
            q = q.Where(v => _db.EmployeeInfo
                .Any(e => e.EmployeeID == v.EmployeeID && e.Appointment == appointmentId));
        }

        // Access scope: drop everything when org-restricted and the closure
        // yielded no employees; otherwise OR-chain filter is already baked
        // into allowedEmployeeIds.
        if (scopeCtx.AllowedEmployeeIds != null)
        {
            if (scopeCtx.AllowedEmployeeIds.Count == 0)
                q = q.Where(_ => false);
            else
            {
                var ids = scopeCtx.AllowedEmployeeIds;
                q = q.Where(v => ids.Contains(v.EmployeeID));
            }
        }
        if (scopeCtx.AllowedMemberTypeIds != null)
        {
            var mtIds = scopeCtx.AllowedMemberTypeIds;
            q = q.Where(v => _db.EmployeeInfo
                .Any(e => e.EmployeeID == v.EmployeeID && e.MemberType != null && mtIds.Contains(e.MemberType.Value)));
        }

        q = q.OrderBy(v => _db.CommonCode
                .Where(c => c.CodeId == v.RankId.Value)
                .Select(c => c.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => _db.MotherOrg
                .Where(m => m.OrgId == v.OrgId.Value)
                .Select(m => m.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => v.ServiceId);

        var totalCount = await q.CountAsync(cancellationToken);
        if (totalCount == 0)
            return new ScopedReportResult<MemberAppointmentReportRow>
            {
                Items = new List<MemberAppointmentReportRow>(),
                TotalCount = 0,
                Scope = scopeCtx.Scope
            };

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        // 10000 is the hard upper bound — large enough for "All records" on
        // any realistic roster, small enough to keep the SQL query from
        // streaming an enormous payload back if a caller passes an absurd value.
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));
        var rows = await q.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);

        var startSer = (page - 1) * take + 1;
        var items = rows.Select((r, i) => new MemberAppointmentReportRow
        {
            Ser = startSer + i,
            OrgName = r.OrgName,
            OrgNameBN = r.OrgNameBN,
            ServiceId = r.ServiceId,
            Rank = r.Rank,
            RankBN = r.RankBN,
            Corps = r.Corps,
            CorpsBN = r.CorpsBN,
            Trade = r.Trade,
            TradeBN = r.TradeBN,
            Name = r.Name,
            NameBN = r.NameBN,
            PresentUnit = r.PresentUnit,
            PresentUnitBN = r.PresentUnitBN,
            JoiningDate = r.JoiningDate?.ToString("yyyy-MM-dd"),
            Rmks = r.Rmks
        }).ToList();

        return new ScopedReportResult<MemberAppointmentReportRow>
        {
            Items = items,
            TotalCount = totalCount,
            Scope = scopeCtx.Scope
        };
    }

    public async Task<ScopedReportResult<BatchCourseReportRow>> GetBatchCourseReportAsync(
        BatchCourseReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var scopeCtx = await ResolveReportScopeAsync(currentUserId, cancellationToken);
        if (scopeCtx.Scope.OrgScopeRestricted)
            request.PostingStatus = "Servings";

        var q = _db.VwReportBatchCourse.AsNoTracking();

        if (request.OrgId.HasValue && request.OrgId.Value > 0)
            q = q.Where(v => v.OrgId == request.OrgId.Value);
        if (request.RankId.HasValue && request.RankId.Value > 0)
            q = q.Where(v => v.RankId == request.RankId.Value);
        if (request.TradeId.HasValue && request.TradeId.Value > 0)
            q = q.Where(v => v.TradeId == request.TradeId.Value);
        if (!string.IsNullOrWhiteSpace(request.PostingStatus))
        {
            var empIds = GetEmployeeIdsByPostingStatus(request.PostingStatus);
            q = q.Where(v => empIds.Contains(v.EmployeeID));
        }
        if (request.CourseBatchId.HasValue && request.CourseBatchId.Value > 0)
            q = q.Where(v => v.CourseNameId == request.CourseBatchId.Value);

        if (scopeCtx.AllowedEmployeeIds != null)
        {
            if (scopeCtx.AllowedEmployeeIds.Count == 0) q = q.Where(_ => false);
            else { var ids = scopeCtx.AllowedEmployeeIds; q = q.Where(v => ids.Contains(v.EmployeeID)); }
        }
        if (scopeCtx.AllowedMemberTypeIds != null)
        {
            var mtIds = scopeCtx.AllowedMemberTypeIds;
            q = q.Where(v => _db.EmployeeInfo
                .Any(e => e.EmployeeID == v.EmployeeID && e.MemberType != null && mtIds.Contains(e.MemberType.Value)));
        }

        q = q.OrderBy(v => _db.CommonCode
                .Where(c => c.CodeId == v.RankId.Value)
                .Select(c => c.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => _db.MotherOrg
                .Where(m => m.OrgId == v.OrgId.Value)
                .Select(m => m.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => v.ServiceId);

        var totalCount = await q.CountAsync(cancellationToken);
        if (totalCount == 0)
            return new ScopedReportResult<BatchCourseReportRow> { Items = new(), TotalCount = 0, Scope = scopeCtx.Scope };

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        // 10000 is the hard upper bound — large enough for "All records" on
        // any realistic roster, small enough to keep the SQL query from
        // streaming an enormous payload back if a caller passes an absurd value.
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));
        var rows = await q.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);

        var startSer = (page - 1) * take + 1;
        var items = rows.Select((r, i) => new BatchCourseReportRow
        {
            Ser = startSer + i,
            OrgName = r.OrgName,
            OrgNameBN = r.OrgNameBN,
            ServiceId = r.ServiceId,
            Rank = r.Rank,
            RankBN = r.RankBN,
            Corps = r.Corps,
            CorpsBN = r.CorpsBN,
            Trade = r.Trade,
            TradeBN = r.TradeBN,
            Name = r.Name,
            NameBN = r.NameBN,
            PresentUnit = r.PresentUnit,
            PresentUnitBN = r.PresentUnitBN,
            CourseBatch = r.CourseBatch,
            CourseBatchBN = r.CourseBatchBN,
            Rmks = r.Rmks
        }).ToList();

        return new ScopedReportResult<BatchCourseReportRow> { Items = items, TotalCount = totalCount, Scope = scopeCtx.Scope };
    }

    public async Task<ScopedReportResult<EducationReportRow>> GetEducationReportAsync(
        EducationReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var scopeCtx = await ResolveReportScopeAsync(currentUserId, cancellationToken);
        if (scopeCtx.Scope.OrgScopeRestricted)
            request.PostingStatus = "Servings";

        var q = _db.VwReportEducation.AsNoTracking();

        if (request.OrgId.HasValue && request.OrgId.Value > 0)
            q = q.Where(v => v.OrgId == request.OrgId.Value);
        if (request.RankId.HasValue && request.RankId.Value > 0)
            q = q.Where(v => v.RankId == request.RankId.Value);
        if (request.TradeId.HasValue && request.TradeId.Value > 0)
            q = q.Where(v => v.TradeId == request.TradeId.Value);
        if (!string.IsNullOrWhiteSpace(request.PostingStatus))
        {
            var empIds = GetEmployeeIdsByPostingStatus(request.PostingStatus);
            q = q.Where(v => empIds.Contains(v.EmployeeID));
        }
        if (request.QualificationId.HasValue && request.QualificationId.Value > 0)
            q = q.Where(v => v.ExamNameId == request.QualificationId.Value);
        if (request.SubjectId.HasValue && request.SubjectId.Value > 0)
            q = q.Where(v => v.SubjectNameId == request.SubjectId.Value);

        if (scopeCtx.AllowedEmployeeIds != null)
        {
            if (scopeCtx.AllowedEmployeeIds.Count == 0) q = q.Where(_ => false);
            else { var ids = scopeCtx.AllowedEmployeeIds; q = q.Where(v => ids.Contains(v.EmployeeID)); }
        }
        if (scopeCtx.AllowedMemberTypeIds != null)
        {
            var mtIds = scopeCtx.AllowedMemberTypeIds;
            q = q.Where(v => _db.EmployeeInfo
                .Any(e => e.EmployeeID == v.EmployeeID && e.MemberType != null && mtIds.Contains(e.MemberType.Value)));
        }

        q = q.OrderBy(v => _db.CommonCode
                .Where(c => c.CodeId == v.RankId.Value)
                .Select(c => c.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => _db.MotherOrg
                .Where(m => m.OrgId == v.OrgId.Value)
                .Select(m => m.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => v.ServiceId);

        var totalCount = await q.CountAsync(cancellationToken);
        if (totalCount == 0)
            return new ScopedReportResult<EducationReportRow> { Items = new(), TotalCount = 0, Scope = scopeCtx.Scope };

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        // 10000 is the hard upper bound — large enough for "All records" on
        // any realistic roster, small enough to keep the SQL query from
        // streaming an enormous payload back if a caller passes an absurd value.
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));
        var rows = await q.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);

        var startSer = (page - 1) * take + 1;
        var items = rows.Select((r, i) => new EducationReportRow
        {
            Ser = startSer + i,
            OrgName = r.OrgName,
            OrgNameBN = r.OrgNameBN,
            ServiceId = r.ServiceId,
            Rank = r.Rank,
            RankBN = r.RankBN,
            Corps = r.Corps,
            CorpsBN = r.CorpsBN,
            Trade = r.Trade,
            TradeBN = r.TradeBN,
            Name = r.Name,
            NameBN = r.NameBN,
            PresentUnit = r.PresentUnit,
            PresentUnitBN = r.PresentUnitBN,
            HigherEducationQualification = r.HigherEducationQualification,
            HigherEducationQualificationBN = r.HigherEducationQualificationBN,
            Subject = r.Subject,
            SubjectBN = r.SubjectBN
        }).ToList();

        return new ScopedReportResult<EducationReportRow> { Items = items, TotalCount = totalCount, Scope = scopeCtx.Scope };
    }

    public async Task<ScopedReportResult<GenericReportRow>> GetMotherOrgReportAsync(
        GenericReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var scopeCtx = await ResolveReportScopeAsync(currentUserId, cancellationToken);
        if (scopeCtx.Scope.OrgScopeRestricted) request.PostingStatus = "Servings";

        var q = _db.VwReportMotherOrg.AsNoTracking();
        if (request.OrgId.HasValue && request.OrgId.Value > 0)
            q = q.Where(v => v.OrgId == request.OrgId.Value);
        if (request.RankId.HasValue && request.RankId.Value > 0)
            q = q.Where(v => v.RankId == request.RankId.Value);
        if (request.TradeId.HasValue && request.TradeId.Value > 0)
            q = q.Where(v => v.TradeId == request.TradeId.Value);
        if (!string.IsNullOrWhiteSpace(request.PostingStatus))
        {
            var empIds = GetEmployeeIdsByPostingStatus(request.PostingStatus);
            q = q.Where(v => empIds.Contains(v.EmployeeID));
        }
        if (request.CommonCodeId.HasValue && request.CommonCodeId.Value > 0)
            q = q.Where(v => v.FilterCodeId == request.CommonCodeId.Value);
        if (request.MotherUnitId.HasValue && request.MotherUnitId.Value > 0)
            q = q.Where(v => v.MotherUnitId == request.MotherUnitId.Value);
        if (scopeCtx.AllowedEmployeeIds != null)
        {
            if (scopeCtx.AllowedEmployeeIds.Count == 0) q = q.Where(_ => false);
            else { var ids = scopeCtx.AllowedEmployeeIds; q = q.Where(v => ids.Contains(v.EmployeeID)); }
        }
        if (scopeCtx.AllowedMemberTypeIds != null)
        {
            var mtIds = scopeCtx.AllowedMemberTypeIds;
            q = q.Where(v => _db.EmployeeInfo.Any(e => e.EmployeeID == v.EmployeeID && e.MemberType != null && mtIds.Contains(e.MemberType.Value)));
        }
        q = q.OrderBy(v => _db.CommonCode
                .Where(c => c.CodeId == v.RankId.Value)
                .Select(c => c.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => _db.MotherOrg
                .Where(m => m.OrgId == v.OrgId.Value)
                .Select(m => m.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => v.ServiceId);
        return await ProjectGenericReportAsync(q, request.Pagination, scopeCtx.Scope, cancellationToken);
    }

    public async Task<ScopedReportResult<GenericReportRow>> GetOfficerTypeReportAsync(
        GenericReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var scopeCtx = await ResolveReportScopeAsync(currentUserId, cancellationToken);
        if (scopeCtx.Scope.OrgScopeRestricted) request.PostingStatus = "Servings";

        var q = _db.VwReportOfficerType.AsNoTracking();
        if (request.OrgId.HasValue && request.OrgId.Value > 0)
            q = q.Where(v => v.OrgId == request.OrgId.Value);
        if (request.RankId.HasValue && request.RankId.Value > 0)
            q = q.Where(v => v.RankId == request.RankId.Value);
        if (request.TradeId.HasValue && request.TradeId.Value > 0)
            q = q.Where(v => v.TradeId == request.TradeId.Value);
        if (!string.IsNullOrWhiteSpace(request.PostingStatus))
        {
            var empIds = GetEmployeeIdsByPostingStatus(request.PostingStatus);
            q = q.Where(v => empIds.Contains(v.EmployeeID));
        }
        if (request.CommonCodeId.HasValue && request.CommonCodeId.Value > 0)
            q = q.Where(v => v.FilterCodeId == request.CommonCodeId.Value);
        if (scopeCtx.AllowedEmployeeIds != null)
        {
            if (scopeCtx.AllowedEmployeeIds.Count == 0) q = q.Where(_ => false);
            else { var ids = scopeCtx.AllowedEmployeeIds; q = q.Where(v => ids.Contains(v.EmployeeID)); }
        }
        if (scopeCtx.AllowedMemberTypeIds != null)
        {
            var mtIds = scopeCtx.AllowedMemberTypeIds;
            q = q.Where(v => _db.EmployeeInfo.Any(e => e.EmployeeID == v.EmployeeID && e.MemberType != null && mtIds.Contains(e.MemberType.Value)));
        }
        q = q.OrderBy(v => _db.CommonCode
                .Where(c => c.CodeId == v.RankId.Value)
                .Select(c => c.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => _db.MotherOrg
                .Where(m => m.OrgId == v.OrgId.Value)
                .Select(m => m.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => v.ServiceId);
        return await ProjectGenericReportAsync(q, request.Pagination, scopeCtx.Scope, cancellationToken);
    }

    public async Task<ScopedReportResult<GenericReportRow>> GetCorpsReportAsync(
        GenericReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var scopeCtx = await ResolveReportScopeAsync(currentUserId, cancellationToken);
        if (scopeCtx.Scope.OrgScopeRestricted) request.PostingStatus = "Servings";

        var q = _db.VwReportCorps.AsNoTracking();
        if (request.OrgId.HasValue && request.OrgId.Value > 0)
            q = q.Where(v => v.OrgId == request.OrgId.Value);
        if (request.RankId.HasValue && request.RankId.Value > 0)
            q = q.Where(v => v.RankId == request.RankId.Value);
        if (request.TradeId.HasValue && request.TradeId.Value > 0)
            q = q.Where(v => v.TradeId == request.TradeId.Value);
        if (!string.IsNullOrWhiteSpace(request.PostingStatus))
        {
            var empIds = GetEmployeeIdsByPostingStatus(request.PostingStatus);
            q = q.Where(v => empIds.Contains(v.EmployeeID));
        }
        // Multi-value filter (the "N/A" group collapses multiple CodeIds into one option) takes
        // precedence; single CommonCodeId is the legacy single-select path.
        if (request.CommonCodeIds != null && request.CommonCodeIds.Count > 0)
        {
            var ids = request.CommonCodeIds;
            q = q.Where(v => v.FilterCodeId != null && ids.Contains(v.FilterCodeId.Value));
        }
        else if (request.CommonCodeId.HasValue && request.CommonCodeId.Value > 0)
        {
            q = q.Where(v => v.FilterCodeId == request.CommonCodeId.Value);
        }
        if (scopeCtx.AllowedEmployeeIds != null)
        {
            if (scopeCtx.AllowedEmployeeIds.Count == 0) q = q.Where(_ => false);
            else { var ids = scopeCtx.AllowedEmployeeIds; q = q.Where(v => ids.Contains(v.EmployeeID)); }
        }
        if (scopeCtx.AllowedMemberTypeIds != null)
        {
            var mtIds = scopeCtx.AllowedMemberTypeIds;
            q = q.Where(v => _db.EmployeeInfo.Any(e => e.EmployeeID == v.EmployeeID && e.MemberType != null && mtIds.Contains(e.MemberType.Value)));
        }
        q = q.OrderBy(v => _db.CommonCode
                .Where(c => c.CodeId == v.RankId.Value)
                .Select(c => c.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => _db.MotherOrg
                .Where(m => m.OrgId == v.OrgId.Value)
                .Select(m => m.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => v.ServiceId);
        return await ProjectGenericReportAsync(q, request.Pagination, scopeCtx.Scope, cancellationToken);
    }

    public async Task<ScopedReportResult<GenericReportRow>> GetTradeReportAsync(
        GenericReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var scopeCtx = await ResolveReportScopeAsync(currentUserId, cancellationToken);
        if (scopeCtx.Scope.OrgScopeRestricted) request.PostingStatus = "Servings";

        var q = _db.VwReportTrade.AsNoTracking();
        if (request.OrgId.HasValue && request.OrgId.Value > 0)
            q = q.Where(v => v.OrgId == request.OrgId.Value);
        if (request.RankId.HasValue && request.RankId.Value > 0)
            q = q.Where(v => v.RankId == request.RankId.Value);
        // Note: no TradeId secondary filter here — FilterCodeId IS the trade for this report.
        if (!string.IsNullOrWhiteSpace(request.PostingStatus))
        {
            var empIds = GetEmployeeIdsByPostingStatus(request.PostingStatus);
            q = q.Where(v => empIds.Contains(v.EmployeeID));
        }
        if (request.CommonCodeIds != null && request.CommonCodeIds.Count > 0)
        {
            var ids = request.CommonCodeIds;
            q = q.Where(v => v.FilterCodeId != null && ids.Contains(v.FilterCodeId.Value));
        }
        else if (request.CommonCodeId.HasValue && request.CommonCodeId.Value > 0)
        {
            q = q.Where(v => v.FilterCodeId == request.CommonCodeId.Value);
        }
        if (scopeCtx.AllowedEmployeeIds != null)
        {
            if (scopeCtx.AllowedEmployeeIds.Count == 0) q = q.Where(_ => false);
            else { var ids = scopeCtx.AllowedEmployeeIds; q = q.Where(v => ids.Contains(v.EmployeeID)); }
        }
        if (scopeCtx.AllowedMemberTypeIds != null)
        {
            var mtIds = scopeCtx.AllowedMemberTypeIds;
            q = q.Where(v => _db.EmployeeInfo.Any(e => e.EmployeeID == v.EmployeeID && e.MemberType != null && mtIds.Contains(e.MemberType.Value)));
        }
        q = q.OrderBy(v => _db.CommonCode
                .Where(c => c.CodeId == v.RankId.Value)
                .Select(c => c.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => _db.MotherOrg
                .Where(m => m.OrgId == v.OrgId.Value)
                .Select(m => m.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => v.ServiceId);
        return await ProjectGenericReportAsync(q, request.Pagination, scopeCtx.Scope, cancellationToken);
    }

    public async Task<ScopedReportResult<GenericReportRow>> GetRabUnitReportAsync(
        GenericReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var scopeCtx = await ResolveReportScopeAsync(currentUserId, cancellationToken);
        if (scopeCtx.Scope.OrgScopeRestricted) request.PostingStatus = "Servings";

        var q = _db.VwReportRabUnit.AsNoTracking();
        if (request.OrgId.HasValue && request.OrgId.Value > 0)
            q = q.Where(v => v.OrgId == request.OrgId.Value);
        if (request.RankId.HasValue && request.RankId.Value > 0)
            q = q.Where(v => v.RankId == request.RankId.Value);
        if (request.TradeId.HasValue && request.TradeId.Value > 0)
            q = q.Where(v => v.TradeId == request.TradeId.Value);
        if (!string.IsNullOrWhiteSpace(request.PostingStatus))
        {
            var empIds = GetEmployeeIdsByPostingStatus(request.PostingStatus);
            q = q.Where(v => empIds.Contains(v.EmployeeID));
        }
        if (request.CommonCodeId.HasValue && request.CommonCodeId.Value > 0)
            q = q.Where(v => v.FilterCodeId == request.CommonCodeId.Value);
        if (scopeCtx.AllowedEmployeeIds != null)
        {
            if (scopeCtx.AllowedEmployeeIds.Count == 0) q = q.Where(_ => false);
            else { var ids = scopeCtx.AllowedEmployeeIds; q = q.Where(v => ids.Contains(v.EmployeeID)); }
        }
        if (scopeCtx.AllowedMemberTypeIds != null)
        {
            var mtIds = scopeCtx.AllowedMemberTypeIds;
            q = q.Where(v => _db.EmployeeInfo.Any(e => e.EmployeeID == v.EmployeeID && e.MemberType != null && mtIds.Contains(e.MemberType.Value)));
        }
        q = q.OrderBy(v => _db.CommonCode
                .Where(c => c.CodeId == v.RankId.Value)
                .Select(c => c.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => _db.MotherOrg
                .Where(m => m.OrgId == v.OrgId.Value)
                .Select(m => m.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => v.ServiceId);
        return await ProjectGenericReportAsync(q, request.Pagination, scopeCtx.Scope, cancellationToken);
    }

    public async Task<ScopedReportResult<GenericReportRow>> GetWingsReportAsync(
        GenericReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var scopeCtx = await ResolveReportScopeAsync(currentUserId, cancellationToken);
        if (scopeCtx.Scope.OrgScopeRestricted) request.PostingStatus = "Servings";

        var q = _db.VwReportWings.AsNoTracking();
        if (request.OrgId.HasValue && request.OrgId.Value > 0)
            q = q.Where(v => v.OrgId == request.OrgId.Value);
        if (request.RankId.HasValue && request.RankId.Value > 0)
            q = q.Where(v => v.RankId == request.RankId.Value);
        if (request.TradeId.HasValue && request.TradeId.Value > 0)
            q = q.Where(v => v.TradeId == request.TradeId.Value);
        if (!string.IsNullOrWhiteSpace(request.PostingStatus))
        {
            var empIds = GetEmployeeIdsByPostingStatus(request.PostingStatus);
            q = q.Where(v => empIds.Contains(v.EmployeeID));
        }
        if (request.CommonCodeId.HasValue && request.CommonCodeId.Value > 0)
            q = q.Where(v => v.FilterCodeId == request.CommonCodeId.Value);
        if (scopeCtx.AllowedEmployeeIds != null)
        {
            if (scopeCtx.AllowedEmployeeIds.Count == 0) q = q.Where(_ => false);
            else { var ids = scopeCtx.AllowedEmployeeIds; q = q.Where(v => ids.Contains(v.EmployeeID)); }
        }
        if (scopeCtx.AllowedMemberTypeIds != null)
        {
            var mtIds = scopeCtx.AllowedMemberTypeIds;
            q = q.Where(v => _db.EmployeeInfo.Any(e => e.EmployeeID == v.EmployeeID && e.MemberType != null && mtIds.Contains(e.MemberType.Value)));
        }
        q = q.OrderBy(v => _db.CommonCode
                .Where(c => c.CodeId == v.RankId.Value)
                .Select(c => c.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => _db.MotherOrg
                .Where(m => m.OrgId == v.OrgId.Value)
                .Select(m => m.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => v.ServiceId);
        return await ProjectGenericReportAsync(q, request.Pagination, scopeCtx.Scope, cancellationToken);
    }

    public async Task<ScopedReportResult<BloodGroupReportRow>> GetBloodGroupReportAsync(
        BloodGroupReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var scopeCtx = await ResolveReportScopeAsync(currentUserId, cancellationToken);
        if (scopeCtx.Scope.OrgScopeRestricted) request.PostingStatus = "Servings";

        // BloodGroup lives in PersonalInfo as a free-text string, surfaced via
        // vw_EmployeePersonalServiceOverview alongside org / rank / corps / trade / unit.
        var q = _db.VwEmployeePersonalServiceOverview.AsNoTracking().AsQueryable();

        if (request.OrgId.HasValue && request.OrgId.Value > 0)
            q = q.Where(v => v.MotherOrganizationId == request.OrgId.Value);
        if (request.RankId.HasValue && request.RankId.Value > 0)
            q = q.Where(v => v.ArmyRankId == request.RankId.Value);
        if (request.TradeId.HasValue && request.TradeId.Value > 0)
            q = q.Where(v => v.TradeId == request.TradeId.Value);
        if (!string.IsNullOrWhiteSpace(request.BloodGroup))
        {
            var bg = request.BloodGroup.Trim();
            q = q.Where(v => v.BloodGroup == bg);
        }
        if (!string.IsNullOrWhiteSpace(request.PostingStatus))
        {
            var empIds = GetEmployeeIdsByPostingStatus(request.PostingStatus);
            q = q.Where(v => empIds.Contains(v.EmployeeID));
        }
        if (scopeCtx.AllowedEmployeeIds != null)
        {
            if (scopeCtx.AllowedEmployeeIds.Count == 0) q = q.Where(_ => false);
            else { var ids = scopeCtx.AllowedEmployeeIds; q = q.Where(v => ids.Contains(v.EmployeeID)); }
        }
        if (scopeCtx.AllowedMemberTypeIds != null)
        {
            var mtIds = scopeCtx.AllowedMemberTypeIds;
            q = q.Where(v => _db.EmployeeInfo.Any(e => e.EmployeeID == v.EmployeeID && e.MemberType != null && mtIds.Contains(e.MemberType.Value)));
        }

        q = q.OrderBy(v => _db.CommonCode
                .Where(c => c.CodeId == v.ArmyRankId)
                .Select(c => c.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => _db.MotherOrg
                .Where(m => m.OrgId == v.MotherOrganizationId)
                .Select(m => m.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => v.ServiceId);

        var totalCount = await q.CountAsync(cancellationToken);
        if (totalCount == 0)
            return new ScopedReportResult<BloodGroupReportRow> { Items = new(), TotalCount = 0, Scope = scopeCtx.Scope };

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        // 10000 is the hard upper bound — large enough for "All records" on
        // any realistic roster, small enough to keep the SQL query from
        // streaming an enormous payload back if a caller passes an absurd value.
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));
        var rows = await q.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);

        var startSer = (page - 1) * take + 1;
        var items = rows.Select((r, i) => new BloodGroupReportRow
        {
            Ser           = startSer + i,
            OrgName       = r.MotherOrganization,
            OrgNameBN     = r.MotherOrganizationBN,
            ServiceId     = r.ServiceId,
            Rank          = r.ArmyRank,
            RankBN        = r.ArmyRankBN,
            Corps         = r.Corps,
            CorpsBN       = r.CorpsBN,
            Trade         = r.Trade,
            TradeBN       = r.TradeBN,
            Name          = r.NameEnglish,
            NameBN        = r.NameBN,
            PresentUnit   = r.RABUnit,
            PresentUnitBN = r.RABUnitBN,
            BloodGroup    = r.BloodGroup,
            Rmks          = null
        }).ToList();
        return new ScopedReportResult<BloodGroupReportRow> { Items = items, TotalCount = totalCount, Scope = scopeCtx.Scope };
    }

    /// <summary>
    /// Confidential Remarks report — isolated query path (does not touch the
    /// dynamic-report pipeline). Only employees with at least one confidential
    /// remark are included; optional RemarksSearchText narrows by Contains.
    /// </summary>
    public async Task<ScopedReportResult<Dictionary<string, object>>> GetConfidentialRemarksReportAsync(
        ConfidentialRemarksReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var scopeCtx = await ResolveReportScopeAsync(currentUserId, cancellationToken);
        if (scopeCtx.Scope.OrgScopeRestricted)
            request.PostingStatus = "Servings";

        var searchText = request.RemarksSearchText?.Trim();
        var requested = request.Columns is { Count: > 0 }
            ? request.Columns
            : new List<string>
            {
                "serviceId", "armyRank", "corps", "trade", "nameEnglish", "nameBangla", "rabUnit",
            };
        var effectiveColumns = EmployeeBaseRowProjector.ExpandColumns(requested);

        var q = _db.VwDynamicReportEmployeeBase
            .AsNoTracking()
            .Where(v => _db.AdditionalRemarksInfo.Any(a =>
                a.EmployeeID == v.EmployeeID
                && a.IsConfidential
                && a.AdditionalRemarks != null
                && a.AdditionalRemarks != ""
                && (string.IsNullOrWhiteSpace(searchText) || a.AdditionalRemarks.Contains(searchText))));

        // Identifier fields use EXACT match — searching RAB ID "1234" must not
        // also surface "12345"/"123456".
        var idSearch = request.IdSearchText?.Trim();
        if (!string.IsNullOrWhiteSpace(idSearch))
            q = q.Where(v => v.ServiceId == idSearch || v.RABID == idSearch);

        if (request.OrgIds is { Count: > 0 })
            q = q.Where(v => v.MotherOrganizationId != null && request.OrgIds.Contains(v.MotherOrganizationId.Value));
        if (request.MemberTypeIds is { Count: > 0 })
            q = q.Where(v => v.MemberTypeId != null && request.MemberTypeIds.Contains(v.MemberTypeId.Value));
        if (request.RankIds is { Count: > 0 })
            q = q.Where(v => v.ArmyRankId != null && request.RankIds.Contains(v.ArmyRankId.Value));
        // RAB Rank is a universal tier (EquivalentName); RankEquivalent maps it
        // to the per-org MotherOrgRanks. EXISTS keeps it indexed on
        // EquivalentNameID instead of expanding the tiers client-side.
        if (request.RabRankIds is { Count: > 0 })
        {
            var rabRankIds = request.RabRankIds;
            q = q.Where(v => v.ArmyRankId != null
                && _db.RankEquivalent.Any(r =>
                    rabRankIds.Contains(r.EquivalentNameID)
                    && r.MotherOrgRankId == v.ArmyRankId.Value));
        }
        if (request.CorpsIds is { Count: > 0 })
            q = q.Where(v => v.CorpsId != null && request.CorpsIds.Contains(v.CorpsId.Value));
        if (request.TradeIds is { Count: > 0 })
            q = q.Where(v => v.TradeId != null && request.TradeIds.Contains(v.TradeId.Value));
        if (request.RabOrgNodeIds is { Count: > 0 })
        {
            var nodes = request.RabOrgNodeIds;
            q = q.Where(v =>
                (v.RABUnitId != null && nodes.Contains(v.RABUnitId.Value))
                || (v.RABWingId != null && nodes.Contains(v.RABWingId.Value))
                || (v.RABBranchId != null && nodes.Contains(v.RABBranchId.Value))
                || (v.RABSubBranchId != null && nodes.Contains(v.RABSubBranchId.Value))
                || (v.RABSectionId != null && nodes.Contains(v.RABSectionId.Value))
                || (v.RABSubSectionId != null && nodes.Contains(v.RABSubSectionId.Value)));
        }

        var isSupernumerary = string.Equals(request.PostingStatus, "Supernumerary", StringComparison.Ordinal);
        var postingStatus = (scopeCtx.Scope.OrgScopeRestricted && !isSupernumerary)
            ? "Servings"
            : request.PostingStatus;
        if (!string.IsNullOrWhiteSpace(postingStatus))
        {
            if (postingStatus == "Supernumerary")
            {
                q = q.Where(v =>
                    v.PostingStatus == "Supernumerary"
                    || v.PostingStatus == "Pending"
                    || v.PostingStatus == "PendingForJoining");
            }
            else
            {
                q = q.Where(v => v.PostingStatus == postingStatus);
            }
        }

        if (!isSupernumerary && scopeCtx.AllowedEmployeeIds != null)
        {
            if (scopeCtx.AllowedEmployeeIds.Count == 0) q = q.Where(_ => false);
            else q = q.Where(v => scopeCtx.AllowedEmployeeIds.Contains(v.EmployeeID));
        }

        if (scopeCtx.AllowedMemberTypeIds is { Count: > 0 })
        {
            var mtIds = scopeCtx.AllowedMemberTypeIds;
            q = q.Where(v => v.MemberTypeId.HasValue && mtIds.Contains(v.MemberTypeId.Value));
        }

        q = q.OrderBy(v => _db.CommonCode
                .Where(c => c.CodeId == v.ArmyRankId)
                .Select(c => c.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => _db.MotherOrg
                .Where(m => m.OrgId == v.MotherOrganizationId)
                .Select(m => m.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => v.ServiceId);

        var totalCount = await q.CountAsync(cancellationToken);
        if (totalCount == 0)
            return new ScopedReportResult<Dictionary<string, object>> { Items = new(), TotalCount = 0, Scope = scopeCtx.Scope };

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));
        var rows = await q.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);

        var pageEmpIds = rows.Select(r => r.EmployeeID).ToList();
        var remarksQuery = _db.AdditionalRemarksInfo
            .AsNoTracking()
            .Where(a => pageEmpIds.Contains(a.EmployeeID)
                        && a.IsConfidential
                        && a.AdditionalRemarks != null
                        && a.AdditionalRemarks != "");
        if (!string.IsNullOrWhiteSpace(searchText))
            remarksQuery = remarksQuery.Where(a => a.AdditionalRemarks.Contains(searchText));

        var remarks = await remarksQuery
            .OrderBy(a => a.EmployeeID)
            .ThenBy(a => a.AdditionalRemarksId)
            .Select(a => new { a.EmployeeID, a.AdditionalRemarks })
            .ToListAsync(cancellationToken);

        var remarksByEmp = remarks
            .GroupBy(a => a.EmployeeID)
            .ToDictionary(
                g => g.Key,
                g =>
                {
                    var texts = g.Select(x => x.AdditionalRemarks.Trim()).Where(t => t.Length > 0).ToList();
                    if (texts.Count == 0) return string.Empty;
                    if (texts.Count == 1) return texts[0];
                    return string.Join("\n", texts.Select(t => $"• {t}"));
                });

        var startSer = (page - 1) * take + 1;
        var items = rows.Select((r, i) =>
        {
            var dict = EmployeeBaseRowProjector.ProjectRow(r, effectiveColumns);
            dict["ser"] = startSer + i;
            dict["confidentialRemarks"] = remarksByEmp.GetValueOrDefault(r.EmployeeID) ?? string.Empty;
            return dict;
        }).ToList();

        if (request.Columns != null
            && request.Columns.Contains("rmks", StringComparer.OrdinalIgnoreCase))
        {
            await EnrichNonConfidentialRemarksAsync(items, cancellationToken);
        }

        return new ScopedReportResult<Dictionary<string, object>> { Items = items, TotalCount = totalCount, Scope = scopeCtx.Scope };
    }

    /// <summary>
    /// Fills "rmks" on confidential-remarks report rows with non-confidential
    /// AdditionalRemarksInfo entries (same shape as the dynamic employee report).
    /// </summary>
    private async Task EnrichNonConfidentialRemarksAsync(
        List<Dictionary<string, object>> items,
        CancellationToken cancellationToken)
    {
        var empIds = items
            .Select(i => i.TryGetValue("employeeId", out var o) && o is int id ? id : 0)
            .Where(id => id != 0)
            .Distinct()
            .ToList();
        if (empIds.Count == 0) return;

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

    public Task<ScopedReportResult<GenericReportRow>> GetPersonalQualificationReportAsync(
        GenericReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default)
        => GetQualificationReportAsync(request, qualificationField: "Personal", currentUserId, cancellationToken);

    public Task<ScopedReportResult<GenericReportRow>> GetProfessionalQualificationReportAsync(
        GenericReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default)
        => GetQualificationReportAsync(request, qualificationField: "Professional", currentUserId, cancellationToken);

    /// <summary>
    /// RAB Rank report: caller picks an EquivalentName (universal RAB rank tier) via CommonCodeId.
    /// We look up every MotherOrgRank tied to that EquivalentName in RankEquivalent, then filter
    /// vw_EmployeePersonalServiceOverview down to employees whose ArmyRankId is in that set.
    /// Org/Trade/PostingStatus filters apply as in the other generic reports.
    /// </summary>
    public async Task<ScopedReportResult<GenericReportRow>> GetRabRankReportAsync(
        GenericReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var scopeCtx = await ResolveReportScopeAsync(currentUserId, cancellationToken);
        if (scopeCtx.Scope.OrgScopeRestricted) request.PostingStatus = "Servings";

        var q = _db.VwEmployeePersonalServiceOverview.AsNoTracking().AsQueryable();

        if (request.OrgId.HasValue && request.OrgId.Value > 0)
            q = q.Where(v => v.MotherOrganizationId == request.OrgId.Value);
        if (request.TradeId.HasValue && request.TradeId.Value > 0)
            q = q.Where(v => v.TradeId == request.TradeId.Value);
        if (request.CommonCodeId.HasValue && request.CommonCodeId.Value > 0)
        {
            var equivalentNameId = request.CommonCodeId.Value;
            var rankIds = _db.RankEquivalent
                .Where(r => r.EquivalentNameID == equivalentNameId)
                .Select(r => r.MotherOrgRankId);
            q = q.Where(v => v.ArmyRankId != null && rankIds.Contains(v.ArmyRankId.Value));
        }
        if (!string.IsNullOrWhiteSpace(request.PostingStatus))
        {
            var empIds = GetEmployeeIdsByPostingStatus(request.PostingStatus);
            q = q.Where(v => empIds.Contains(v.EmployeeID));
        }
        if (scopeCtx.AllowedEmployeeIds != null)
        {
            if (scopeCtx.AllowedEmployeeIds.Count == 0) q = q.Where(_ => false);
            else { var ids = scopeCtx.AllowedEmployeeIds; q = q.Where(v => ids.Contains(v.EmployeeID)); }
        }
        if (scopeCtx.AllowedMemberTypeIds != null)
        {
            var mtIds = scopeCtx.AllowedMemberTypeIds;
            q = q.Where(v => _db.EmployeeInfo.Any(e => e.EmployeeID == v.EmployeeID && e.MemberType != null && mtIds.Contains(e.MemberType.Value)));
        }

        q = q.OrderBy(v => _db.CommonCode
                .Where(c => c.CodeId == v.ArmyRankId)
                .Select(c => c.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => _db.MotherOrg
                .Where(m => m.OrgId == v.MotherOrganizationId)
                .Select(m => m.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => v.ServiceId);

        var totalCount = await q.CountAsync(cancellationToken);
        if (totalCount == 0)
            return new ScopedReportResult<GenericReportRow> { Items = new(), TotalCount = 0, Scope = scopeCtx.Scope };

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        // 10000 is the hard upper bound — large enough for "All records" on
        // any realistic roster, small enough to keep the SQL query from
        // streaming an enormous payload back if a caller passes an absurd value.
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));
        var rows = await q.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);

        var startSer = (page - 1) * take + 1;
        var items = rows.Select((r, i) => new GenericReportRow
        {
            Ser           = startSer + i,
            OrgName       = r.MotherOrganization,
            OrgNameBN     = r.MotherOrganizationBN,
            ServiceId     = r.ServiceId,
            Rank          = r.ArmyRank,
            RankBN        = r.ArmyRankBN,
            Corps         = r.Corps,
            CorpsBN       = r.CorpsBN,
            Trade         = r.Trade,
            TradeBN       = r.TradeBN,
            Name          = r.NameEnglish,
            NameBN        = r.NameBN,
            PresentUnit   = r.RABUnit,
            PresentUnitBN = r.RABUnitBN,
            Rmks          = null
        }).ToList();
        return new ScopedReportResult<GenericReportRow> { Items = items, TotalCount = totalCount, Scope = scopeCtx.Scope };
    }

    /// <summary>
    /// Special Qualifications are stored as a CSV of CommonCode ids on EmployeeInfo.SpecialQualifications
    /// (e.g. "12,45,78"). Filter by membership using LIKE '%,X,%' with the CSV padded on both sides
    /// so partial matches (e.g. "1" matching "12") are avoided. Display fields come from
    /// vw_EmployeePersonalServiceOverview joined by EmployeeID.
    /// </summary>
    public async Task<ScopedReportResult<GenericReportRow>> GetSpecialQualificationReportAsync(
        GenericReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var scopeCtx = await ResolveReportScopeAsync(currentUserId, cancellationToken);
        if (scopeCtx.Scope.OrgScopeRestricted) request.PostingStatus = "Servings";

        var q = _db.VwEmployeePersonalServiceOverview.AsNoTracking().AsQueryable();

        if (request.OrgId.HasValue && request.OrgId.Value > 0)
            q = q.Where(v => v.MotherOrganizationId == request.OrgId.Value);
        if (request.RankId.HasValue && request.RankId.Value > 0)
            q = q.Where(v => v.ArmyRankId == request.RankId.Value);
        if (request.TradeId.HasValue && request.TradeId.Value > 0)
            q = q.Where(v => v.TradeId == request.TradeId.Value);
        if (request.CommonCodeId.HasValue && request.CommonCodeId.Value > 0)
        {
            var token = "," + request.CommonCodeId.Value + ",";
            var empIds = _db.EmployeeInfo
                .Where(e => e.SpecialQualifications != null
                    && ("," + e.SpecialQualifications + ",").Contains(token))
                .Select(e => e.EmployeeID);
            q = q.Where(v => empIds.Contains(v.EmployeeID));
        }
        if (!string.IsNullOrWhiteSpace(request.PostingStatus))
        {
            var empIds = GetEmployeeIdsByPostingStatus(request.PostingStatus);
            q = q.Where(v => empIds.Contains(v.EmployeeID));
        }
        if (scopeCtx.AllowedEmployeeIds != null)
        {
            if (scopeCtx.AllowedEmployeeIds.Count == 0) q = q.Where(_ => false);
            else { var ids = scopeCtx.AllowedEmployeeIds; q = q.Where(v => ids.Contains(v.EmployeeID)); }
        }
        if (scopeCtx.AllowedMemberTypeIds != null)
        {
            var mtIds = scopeCtx.AllowedMemberTypeIds;
            q = q.Where(v => _db.EmployeeInfo.Any(e => e.EmployeeID == v.EmployeeID && e.MemberType != null && mtIds.Contains(e.MemberType.Value)));
        }

        q = q.OrderBy(v => _db.CommonCode
                .Where(c => c.CodeId == v.ArmyRankId)
                .Select(c => c.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => _db.MotherOrg
                .Where(m => m.OrgId == v.MotherOrganizationId)
                .Select(m => m.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => v.ServiceId);

        var totalCount = await q.CountAsync(cancellationToken);
        if (totalCount == 0)
            return new ScopedReportResult<GenericReportRow> { Items = new(), TotalCount = 0, Scope = scopeCtx.Scope };

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        // 10000 is the hard upper bound — large enough for "All records" on
        // any realistic roster, small enough to keep the SQL query from
        // streaming an enormous payload back if a caller passes an absurd value.
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));
        var rows = await q.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);

        var startSer = (page - 1) * take + 1;
        var items = rows.Select((r, i) => new GenericReportRow
        {
            Ser           = startSer + i,
            OrgName       = r.MotherOrganization,
            OrgNameBN     = r.MotherOrganizationBN,
            ServiceId     = r.ServiceId,
            Rank          = r.ArmyRank,
            RankBN        = r.ArmyRankBN,
            Corps         = r.Corps,
            CorpsBN       = r.CorpsBN,
            Trade         = r.Trade,
            TradeBN       = r.TradeBN,
            Name          = r.NameEnglish,
            NameBN        = r.NameBN,
            PresentUnit   = r.RABUnit,
            PresentUnitBN = r.RABUnitBN,
            Rmks          = null
        }).ToList();
        return new ScopedReportResult<GenericReportRow> { Items = items, TotalCount = totalCount, Scope = scopeCtx.Scope };
    }

    /// <summary>
    /// Shared backing query for Personal/Professional Qualification reports. Both pull from
    /// vw_EmployeePersonalServiceOverview, applying the same Org/Rank/Trade/PostingStatus
    /// filters as the other generic reports, plus a CommonCodeId match against the relevant
    /// qualification column.
    /// </summary>
    private async Task<ScopedReportResult<GenericReportRow>> GetQualificationReportAsync(
        GenericReportRequest request,
        string qualificationField,
        string? currentUserId,
        CancellationToken cancellationToken)
    {
        var scopeCtx = await ResolveReportScopeAsync(currentUserId, cancellationToken);
        if (scopeCtx.Scope.OrgScopeRestricted) request.PostingStatus = "Servings";

        var q = _db.VwEmployeePersonalServiceOverview.AsNoTracking().AsQueryable();

        if (request.OrgId.HasValue && request.OrgId.Value > 0)
            q = q.Where(v => v.MotherOrganizationId == request.OrgId.Value);
        if (request.RankId.HasValue && request.RankId.Value > 0)
            q = q.Where(v => v.ArmyRankId == request.RankId.Value);
        if (request.TradeId.HasValue && request.TradeId.Value > 0)
            q = q.Where(v => v.TradeId == request.TradeId.Value);
        if (request.CommonCodeId.HasValue && request.CommonCodeId.Value > 0)
        {
            // ...Id columns are now CSV of CommonCode ids (multi-select); match
            // membership with a delimiter-padded Contains so "5" doesn't match "15".
            var qid = "," + request.CommonCodeId.Value + ",";
            q = qualificationField == "Personal"
                ? q.Where(v => ("," + v.PersonalQualificationId + ",").Contains(qid))
                : q.Where(v => ("," + v.ProfessionalQualificationId + ",").Contains(qid));
        }
        if (!string.IsNullOrWhiteSpace(request.PostingStatus))
        {
            var empIds = GetEmployeeIdsByPostingStatus(request.PostingStatus);
            q = q.Where(v => empIds.Contains(v.EmployeeID));
        }
        if (scopeCtx.AllowedEmployeeIds != null)
        {
            if (scopeCtx.AllowedEmployeeIds.Count == 0) q = q.Where(_ => false);
            else { var ids = scopeCtx.AllowedEmployeeIds; q = q.Where(v => ids.Contains(v.EmployeeID)); }
        }
        if (scopeCtx.AllowedMemberTypeIds != null)
        {
            var mtIds = scopeCtx.AllowedMemberTypeIds;
            q = q.Where(v => _db.EmployeeInfo.Any(e => e.EmployeeID == v.EmployeeID && e.MemberType != null && mtIds.Contains(e.MemberType.Value)));
        }

        q = q.OrderBy(v => _db.CommonCode
                .Where(c => c.CodeId == v.ArmyRankId)
                .Select(c => c.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => _db.MotherOrg
                .Where(m => m.OrgId == v.MotherOrganizationId)
                .Select(m => m.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => v.ServiceId);

        var totalCount = await q.CountAsync(cancellationToken);
        if (totalCount == 0)
            return new ScopedReportResult<GenericReportRow> { Items = new(), TotalCount = 0, Scope = scopeCtx.Scope };

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        // 10000 is the hard upper bound — large enough for "All records" on
        // any realistic roster, small enough to keep the SQL query from
        // streaming an enormous payload back if a caller passes an absurd value.
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));
        var rows = await q.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);

        var startSer = (page - 1) * take + 1;
        var items = rows.Select((r, i) => new GenericReportRow
        {
            Ser           = startSer + i,
            OrgName       = r.MotherOrganization,
            OrgNameBN     = r.MotherOrganizationBN,
            ServiceId     = r.ServiceId,
            Rank          = r.ArmyRank,
            RankBN        = r.ArmyRankBN,
            Corps         = r.Corps,
            CorpsBN       = r.CorpsBN,
            Trade         = r.Trade,
            TradeBN       = r.TradeBN,
            Name          = r.NameEnglish,
            NameBN        = r.NameBN,
            PresentUnit   = r.RABUnit,
            PresentUnitBN = r.RABUnitBN,
            Rmks          = null
        }).ToList();
        return new ScopedReportResult<GenericReportRow> { Items = items, TotalCount = totalCount, Scope = scopeCtx.Scope };
    }

    public async Task<ScopedReportResult<FamilyOccupationReportRow>> GetFamilyOccupationReportAsync(
        FamilyOccupationReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var scopeCtx = await ResolveReportScopeAsync(currentUserId, cancellationToken);
        // Org-restricted callers can only see currently-serving members
        // (only Servings carries a RAB placement). Override regardless of UI.
        if (scopeCtx.Scope.OrgScopeRestricted)
            request.PostingStatus = "Servings";

        var q = from fm in _db.FamilyInfo.AsNoTracking()
                join emp in _db.EmployeeInfo.AsNoTracking() on fm.EmployeeId equals emp.EmployeeID
                join org in _db.MotherOrg.AsNoTracking() on emp.OrgId equals org.OrgId into orgJoin
                from org in orgJoin.DefaultIfEmpty()
                join unit in _db.MotherOrg.AsNoTracking() on emp.LastMotherUnit equals unit.OrgId into unitJoin
                from unit in unitJoin.DefaultIfEmpty()
                select new
                {
                    fm.EmployeeId,
                    fm.FMID,
                    fm.NameEN,
                    fm.NameBN,
                    fm.Relation,
                    fm.Occupation,
                    fm.OccupationDetails,
                    emp.ServiceId,
                    emp.RABID,
                    emp.NID,
                    emp.FullNameEN,
                    emp.FullNameBN,
                    emp.PostingStatus,
                    emp.OrgId,
                    emp.Rank,
                    emp.MemberType,
                    OrgName = org != null ? org.OrgNameEN : null,
                    OrgNameBN = org != null ? org.OrgNameBN : null,
                    RankEN = _db.CommonCode.Where(c => c.CodeId == emp.Rank).Select(c => c.CodeValueEN).FirstOrDefault(),
                    RankBN = _db.CommonCode.Where(c => c.CodeId == emp.Rank).Select(c => c.CodeValueBN).FirstOrDefault(),
                    OccupationEN = _db.CommonCode.Where(c => c.CodeId == fm.Occupation).Select(c => c.CodeValueEN).FirstOrDefault(),
                    OccupationBN = _db.CommonCode.Where(c => c.CodeId == fm.Occupation).Select(c => c.CodeValueBN).FirstOrDefault(),
                    RelationEN = _db.CommonCode.Where(c => c.CodeId == fm.Relation).Select(c => c.CodeValueEN).FirstOrDefault(),
                    RelationBN = _db.CommonCode.Where(c => c.CodeId == fm.Relation).Select(c => c.CodeValueBN).FirstOrDefault(),
                };

        // Member-type allowlist — non-null means restrict; empty means "no
        // matching member types" so zero rows. Null = unrestricted on this axis.
        if (scopeCtx.AllowedMemberTypeIds != null)
        {
            if (scopeCtx.AllowedMemberTypeIds.Count == 0)
                return new ScopedReportResult<FamilyOccupationReportRow> { Items = new(), TotalCount = 0, Scope = scopeCtx.Scope };
            var allowedMt = scopeCtx.AllowedMemberTypeIds;
            q = q.Where(r => r.MemberType.HasValue && allowedMt.Contains(r.MemberType.Value));
        }

        // Org-tree closure — null = unrestricted; empty = restricted but
        // nobody matches (short-circuit to zero rows).
        if (scopeCtx.AllowedEmployeeIds != null)
        {
            if (scopeCtx.AllowedEmployeeIds.Count == 0)
                return new ScopedReportResult<FamilyOccupationReportRow> { Items = new(), TotalCount = 0, Scope = scopeCtx.Scope };
            var allowedEmps = scopeCtx.AllowedEmployeeIds;
            q = q.Where(r => allowedEmps.Contains(r.EmployeeId));
        }

        // Apply filters
        if (request.RelationId.HasValue && request.RelationId.Value > 0)
            q = q.Where(r => r.Relation == request.RelationId.Value);
        if (request.OccupationId.HasValue && request.OccupationId.Value > 0)
            q = q.Where(r => r.Occupation == request.OccupationId.Value);
        if (!string.IsNullOrWhiteSpace(request.PostingStatus))
        {
            if (request.PostingStatus == "Supernumerary")
                q = q.Where(r => SupernumeraryStatuses.Contains(r.PostingStatus));
            else
                q = q.Where(r => r.PostingStatus == request.PostingStatus);
        }
        if (!string.IsNullOrWhiteSpace(request.RabId))
            q = q.Where(r => r.RABID == request.RabId.Trim());
        if (!string.IsNullOrWhiteSpace(request.ServiceId))
            q = q.Where(r => r.ServiceId == request.ServiceId.Trim());
        if (!string.IsNullOrWhiteSpace(request.Nid))
            q = q.Where(r => r.NID == request.Nid.Trim());

        // Order by Mother Org Rank SortOrder, then Mother Org SortOrder
        var ordered = q.OrderBy(r => _db.CommonCode
                .Where(c => c.CodeId == r.Rank)
                .Select(c => c.SortOrder)
                .FirstOrDefault())
            .ThenBy(r => _db.MotherOrg
                .Where(m => m.OrgId == r.OrgId)
                .Select(m => m.SortOrder)
                .FirstOrDefault());

        var totalCount = await q.CountAsync(cancellationToken);
        if (totalCount == 0)
            return new ScopedReportResult<FamilyOccupationReportRow> { Items = new(), TotalCount = 0, Scope = scopeCtx.Scope };

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        // 10000 is the hard upper bound — large enough for "All records" on
        // any realistic roster, small enough to keep the SQL query from
        // streaming an enormous payload back if a caller passes an absurd value.
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));
        var rows = await ordered.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);

        var startSer = (page - 1) * take + 1;
        var items = rows.Select((r, i) => new FamilyOccupationReportRow
        {
            Ser = startSer + i,
            FamilyMemberName = r.NameEN,
            FamilyMemberNameBN = r.NameBN,
            Relation = r.RelationEN,
            RelationBN = r.RelationBN,
            Occupation = r.OccupationEN,
            OccupationBN = r.OccupationBN,
            OccupationDetails = r.OccupationDetails,
            Name = r.FullNameEN,
            NameBN = r.FullNameBN,
            RABID = r.RABID,
            ServiceId = r.ServiceId,
            Rank = r.RankEN,
            RankBN = r.RankBN,
            OrgName = r.OrgName,
            OrgNameBN = r.OrgNameBN,
        }).ToList();

        return new ScopedReportResult<FamilyOccupationReportRow> { Items = items, TotalCount = totalCount, Scope = scopeCtx.Scope };
    }

    private static async Task<ScopedReportResult<GenericReportRow>> ProjectGenericReportAsync(
        IQueryable<ReportMotherOrgView> query,
        ReportPaginationRequest pagination,
        ReportAccessibleScope scope,
        CancellationToken cancellationToken)
    {
        var totalCount = await query.CountAsync(cancellationToken);
        if (totalCount == 0)
            return new ScopedReportResult<GenericReportRow> { Items = new(), TotalCount = 0, Scope = scope };
        var pg = pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        // 10000 is the hard upper bound — large enough for "All records" on
        // any realistic roster, small enough to keep the SQL query from
        // streaming an enormous payload back if a caller passes an absurd value.
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));
        var rows = await query.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);
        var startSer = (page - 1) * take + 1;
        var items = rows.Select((r, i) => new GenericReportRow
        {
            Ser = startSer + i,
            OrgName = r.OrgName,
            OrgNameBN = r.OrgNameBN,
            ServiceId = r.ServiceId,
            Rank = r.Rank,
            RankBN = r.RankBN,
            Corps = r.Corps,
            CorpsBN = r.CorpsBN,
            Trade = r.Trade,
            TradeBN = r.TradeBN,
            Name = r.Name,
            NameBN = r.NameBN,
            PresentUnit = r.PresentUnit,
            PresentUnitBN = r.PresentUnitBN,
            Rmks = r.Rmks
        }).ToList();
        return new ScopedReportResult<GenericReportRow> { Items = items, TotalCount = totalCount, Scope = scope };
    }

    private static async Task<ScopedReportResult<GenericReportRow>> ProjectGenericReportAsync(
        IQueryable<ReportOfficerTypeView> query,
        ReportPaginationRequest pagination,
        ReportAccessibleScope scope,
        CancellationToken cancellationToken)
    {
        var totalCount = await query.CountAsync(cancellationToken);
        if (totalCount == 0)
            return new ScopedReportResult<GenericReportRow> { Items = new(), TotalCount = 0, Scope = scope };
        var pg = pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        // 10000 is the hard upper bound — large enough for "All records" on
        // any realistic roster, small enough to keep the SQL query from
        // streaming an enormous payload back if a caller passes an absurd value.
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));
        var rows = await query.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);
        var startSer = (page - 1) * take + 1;
        var items = rows.Select((r, i) => new GenericReportRow
        {
            Ser = startSer + i,
            OrgName = r.OrgName,
            OrgNameBN = r.OrgNameBN,
            ServiceId = r.ServiceId,
            Rank = r.Rank,
            RankBN = r.RankBN,
            Corps = r.Corps,
            CorpsBN = r.CorpsBN,
            Trade = r.Trade,
            TradeBN = r.TradeBN,
            Name = r.Name,
            NameBN = r.NameBN,
            PresentUnit = r.PresentUnit,
            PresentUnitBN = r.PresentUnitBN,
            Rmks = r.Rmks
        }).ToList();
        return new ScopedReportResult<GenericReportRow> { Items = items, TotalCount = totalCount, Scope = scope };
    }

    private static async Task<ScopedReportResult<GenericReportRow>> ProjectGenericReportAsync(
        IQueryable<ReportRabUnitView> query,
        ReportPaginationRequest pagination,
        ReportAccessibleScope scope,
        CancellationToken cancellationToken)
    {
        var totalCount = await query.CountAsync(cancellationToken);
        if (totalCount == 0)
            return new ScopedReportResult<GenericReportRow> { Items = new(), TotalCount = 0, Scope = scope };
        var pg = pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        // 10000 is the hard upper bound — large enough for "All records" on
        // any realistic roster, small enough to keep the SQL query from
        // streaming an enormous payload back if a caller passes an absurd value.
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));
        var rows = await query.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);
        var startSer = (page - 1) * take + 1;
        var items = rows.Select((r, i) => new GenericReportRow
        {
            Ser = startSer + i,
            OrgName = r.OrgName,
            OrgNameBN = r.OrgNameBN,
            ServiceId = r.ServiceId,
            Rank = r.Rank,
            RankBN = r.RankBN,
            Corps = r.Corps,
            CorpsBN = r.CorpsBN,
            Trade = r.Trade,
            TradeBN = r.TradeBN,
            Name = r.Name,
            NameBN = r.NameBN,
            PresentUnit = r.PresentUnit,
            PresentUnitBN = r.PresentUnitBN,
            Rmks = r.Rmks
        }).ToList();
        return new ScopedReportResult<GenericReportRow> { Items = items, TotalCount = totalCount, Scope = scope };
    }

    private static async Task<ScopedReportResult<GenericReportRow>> ProjectGenericReportAsync(
        IQueryable<ReportCorpsView> query,
        ReportPaginationRequest pagination,
        ReportAccessibleScope scope,
        CancellationToken cancellationToken)
    {
        var totalCount = await query.CountAsync(cancellationToken);
        if (totalCount == 0)
            return new ScopedReportResult<GenericReportRow> { Items = new(), TotalCount = 0, Scope = scope };
        var pg = pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        // 10000 is the hard upper bound — large enough for "All records" on
        // any realistic roster, small enough to keep the SQL query from
        // streaming an enormous payload back if a caller passes an absurd value.
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));
        var rows = await query.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);
        var startSer = (page - 1) * take + 1;
        var items = rows.Select((r, i) => new GenericReportRow
        {
            Ser = startSer + i,
            OrgName = r.OrgName,
            OrgNameBN = r.OrgNameBN,
            ServiceId = r.ServiceId,
            Rank = r.Rank,
            RankBN = r.RankBN,
            Corps = r.Corps,
            CorpsBN = r.CorpsBN,
            Trade = r.Trade,
            TradeBN = r.TradeBN,
            Name = r.Name,
            NameBN = r.NameBN,
            PresentUnit = r.PresentUnit,
            PresentUnitBN = r.PresentUnitBN,
            Rmks = r.Rmks
        }).ToList();
        return new ScopedReportResult<GenericReportRow> { Items = items, TotalCount = totalCount, Scope = scope };
    }

    private static async Task<ScopedReportResult<GenericReportRow>> ProjectGenericReportAsync(
        IQueryable<ReportTradeView> query,
        ReportPaginationRequest pagination,
        ReportAccessibleScope scope,
        CancellationToken cancellationToken)
    {
        var totalCount = await query.CountAsync(cancellationToken);
        if (totalCount == 0)
            return new ScopedReportResult<GenericReportRow> { Items = new(), TotalCount = 0, Scope = scope };
        var pg = pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        // 10000 is the hard upper bound — large enough for "All records" on
        // any realistic roster, small enough to keep the SQL query from
        // streaming an enormous payload back if a caller passes an absurd value.
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));
        var rows = await query.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);
        var startSer = (page - 1) * take + 1;
        var items = rows.Select((r, i) => new GenericReportRow
        {
            Ser = startSer + i,
            OrgName = r.OrgName,
            OrgNameBN = r.OrgNameBN,
            ServiceId = r.ServiceId,
            Rank = r.Rank,
            RankBN = r.RankBN,
            Corps = r.Corps,
            CorpsBN = r.CorpsBN,
            Trade = r.Trade,
            TradeBN = r.TradeBN,
            Name = r.Name,
            NameBN = r.NameBN,
            PresentUnit = r.PresentUnit,
            PresentUnitBN = r.PresentUnitBN,
            Rmks = r.Rmks
        }).ToList();
        return new ScopedReportResult<GenericReportRow> { Items = items, TotalCount = totalCount, Scope = scope };
    }

    public async Task<AddressLocationReportResult> GetAddressLocationReportAsync(
        AddressLocationReportRequest request,
        List<int>? allowedOrgNodeIds,
        List<int>? rawSelectedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        CancellationToken cancellationToken = default)
    {
        // Normalise empty → null (treat as unrestricted) so the query short-circuits cleanly.
        if (allowedOrgNodeIds    is { Count: 0 }) allowedOrgNodeIds    = null;
        if (allowedMemberTypeIds is { Count: 0 }) allowedMemberTypeIds = null;

        // All-member-types-selected = no real restriction. Skip filter + chip.
        if (allowedMemberTypeIds is { Count: > 0 })
        {
            var activeMemberTypeCount = await _db.CommonCode
                .AsNoTracking()
                .CountAsync(c => c.CodeType == "EmployeeType" && c.Status == true, cancellationToken);
            if (allowedMemberTypeIds.Count >= activeMemberTypeCount)
                allowedMemberTypeIds = null;
        }

        // When org-tree access is configured, only currently-serving members have a
        // RAB placement to scope against (ex-members lose IsCurrentlyActive rows;
        // supernumeraries have none yet). Override the caller's PostingStatus pick
        // — UI locks the dropdown so this only triggers if a client bypasses it.
        bool orgScopeRestricted = allowedOrgNodeIds != null;
        if (orgScopeRestricted)
            request.PostingStatus = "Servings";

        // Resolve EmployeeIDs reachable through the caller's org-tree closure via
        // currently-active PreviousRABServiceInfo. OR-chain across every hierarchy
        // field so a Branch / Wing / Section pick matches employees placed at
        // that level (or below — closure already includes descendants).
        List<int>? allowedEmployeeIds = null;
        if (allowedOrgNodeIds != null)
        {
            allowedEmployeeIds = await _db.PreviousRABServiceInfo
                .AsNoTracking()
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
        // Join Employee with Address, MotherOrg, and left-join FamilyInfo for relationship lookup
        var q = from emp in _db.EmployeeInfo.AsNoTracking()
                join addr in _db.AddressInfo.AsNoTracking()
                    on emp.EmployeeID equals addr.EmployeeID
                join org in _db.MotherOrg.AsNoTracking() on emp.OrgId equals org.OrgId into orgJoin
                from org in orgJoin.DefaultIfEmpty()
                // Left-join FamilyInfo: FMID > 0 means family member address
                join fm in _db.FamilyInfo.AsNoTracking()
                    on new { addr.EmployeeID, addr.FMID }
                    equals new { EmployeeID = fm.EmployeeId, FMID = (int?)fm.FMID }
                    into fmJoin
                from fm in fmJoin.DefaultIfEmpty()
                select new
                {
                    emp.EmployeeID,
                    emp.ServiceId,
                    emp.RABID,
                    emp.NID,
                    emp.FullNameEN,
                    emp.FullNameBN,
                    emp.PostingStatus,
                    emp.OrgId,
                    emp.Rank,
                    emp.Branch,
                    emp.Trade,
                    addr.Active,
                    addr.LocationType,
                    addr.FMID,
                    addr.HouseRoad,
                    addr.AddressAreaEN,
                    addr.AddressAreaBN,
                    addr.PostCode,
                    // Family member relation (null when FMID is 0/null = employee self)
                    FmRelationId = fm != null ? fm.Relation : (int?)null,
                    OrgName = org != null ? org.OrgNameEN : null,
                    OrgNameBN = org != null ? org.OrgNameBN : null,
                    // RAB Unit from currently active posting
                    RABUnitEN = _db.PreviousRABServiceInfo
                        .Where(p => p.EmployeeID == emp.EmployeeID && p.IsCurrentlyActive)
                        .Select(p => _db.CommonCode.Where(c => c.CodeId == p.RABUnitCodeId).Select(c => c.CodeValueEN).FirstOrDefault())
                        .FirstOrDefault(),
                    RABUnitBN = _db.PreviousRABServiceInfo
                        .Where(p => p.EmployeeID == emp.EmployeeID && p.IsCurrentlyActive)
                        .Select(p => _db.CommonCode.Where(c => c.CodeId == p.RABUnitCodeId).Select(c => c.CodeValueBN).FirstOrDefault())
                        .FirstOrDefault(),
                    // Address owner display: "Self" or relationship name
                    AddressOwnerEN = (addr.FMID == null || addr.FMID == 0)
                        ? "Self"
                        : _db.CommonCode.Where(c => c.CodeId == (fm != null ? fm.Relation : 0)).Select(c => c.CodeValueEN).FirstOrDefault() ?? "Family",
                    AddressOwnerBN = (addr.FMID == null || addr.FMID == 0)
                        ? "নিজ"
                        : _db.CommonCode.Where(c => c.CodeId == (fm != null ? fm.Relation : 0)).Select(c => c.CodeValueBN).FirstOrDefault() ?? "পরিবার",
                    DivisionId = addr.DivisionType,
                    DistrictId = addr.DistrictType,
                    UpazilaId = addr.ThanaType,
                    PostOfficeId = addr.PostOfficeType,
                    RankEN = _db.CommonCode.Where(c => c.CodeId == emp.Rank).Select(c => c.CodeValueEN).FirstOrDefault(),
                    RankBN = _db.CommonCode.Where(c => c.CodeId == emp.Rank).Select(c => c.CodeValueBN).FirstOrDefault(),
                    CorpsEN = _db.CommonCode.Where(c => c.CodeId == emp.Branch).Select(c => c.CodeValueEN).FirstOrDefault(),
                    CorpsBN = _db.CommonCode.Where(c => c.CodeId == emp.Branch).Select(c => c.CodeValueBN).FirstOrDefault(),
                    TradeEN = _db.CommonCode.Where(c => c.CodeId == emp.Trade).Select(c => c.CodeValueEN).FirstOrDefault(),
                    TradeBN = _db.CommonCode.Where(c => c.CodeId == emp.Trade).Select(c => c.CodeValueBN).FirstOrDefault(),
                    DivisionEN = _db.CommonCode.Where(c => c.CodeId == addr.DivisionType).Select(c => c.CodeValueEN).FirstOrDefault(),
                    DivisionBN = _db.CommonCode.Where(c => c.CodeId == addr.DivisionType).Select(c => c.CodeValueBN).FirstOrDefault(),
                    DistrictEN = _db.CommonCode.Where(c => c.CodeId == addr.DistrictType).Select(c => c.CodeValueEN).FirstOrDefault(),
                    DistrictBN = _db.CommonCode.Where(c => c.CodeId == addr.DistrictType).Select(c => c.CodeValueBN).FirstOrDefault(),
                    UpazilaEN = _db.CommonCode.Where(c => c.CodeId == addr.ThanaType).Select(c => c.CodeValueEN).FirstOrDefault(),
                    UpazilaBN = _db.CommonCode.Where(c => c.CodeId == addr.ThanaType).Select(c => c.CodeValueBN).FirstOrDefault(),
                    PostOfficeEN = _db.CommonCode.Where(c => c.CodeId == addr.PostOfficeType).Select(c => c.CodeValueEN).FirstOrDefault(),
                    PostOfficeBN = _db.CommonCode.Where(c => c.CodeId == addr.PostOfficeType).Select(c => c.CodeValueBN).FirstOrDefault(),
                };

        // Address Active filter
        if (request.ActiveOnly.HasValue && request.ActiveOnly.Value)
            q = q.Where(r => r.Active);

        // LocationType filter: "Permanent" matches both Permanent and SpousePermanent,
        // "Present" matches both Present and SpousePresent
        if (!string.IsNullOrWhiteSpace(request.LocationType))
        {
            if (request.LocationType == "Permanent")
                q = q.Where(r => r.LocationType == "Permanent" || r.LocationType == "SpousePermanent");
            else if (request.LocationType == "Present")
                q = q.Where(r => r.LocationType == "Present" || r.LocationType == "SpousePresent");
            else
                q = q.Where(r => r.LocationType == request.LocationType);
        }

        // Address Owner filter: "Self" = FMID is null/0, numeric = Relationship CommonCode ID
        if (!string.IsNullOrWhiteSpace(request.AddressOwner))
        {
            if (request.AddressOwner == "Self")
                q = q.Where(r => r.FMID == null || r.FMID == 0);
            else if (int.TryParse(request.AddressOwner, out var relationId) && relationId > 0)
                q = q.Where(r => r.FMID != null && r.FMID > 0 && r.FmRelationId == relationId);
        }

        // PostingStatus filter
        if (!string.IsNullOrWhiteSpace(request.PostingStatus))
        {
            if (request.PostingStatus == "Supernumerary")
                q = q.Where(r => SupernumeraryStatuses.Contains(r.PostingStatus));
            else
                q = q.Where(r => r.PostingStatus == request.PostingStatus);
        }

        // ── Access scoping ─────────────────────────────────────────────────
        // Member-type allowlist filters on EmployeeInfo.MemberType (joined
        // earlier via the emp alias). Empty list short-circuits to zero rows.
        if (allowedMemberTypeIds != null)
        {
            var mtIds = allowedMemberTypeIds;
            q = q.Where(r => _db.EmployeeInfo
                .Where(e => e.EmployeeID == r.EmployeeID && e.MemberType != null)
                .Any(e => mtIds.Contains(e.MemberType!.Value)));
        }

        // Org-tree closure was resolved into allowedEmployeeIds above (set of
        // EmployeeIDs whose currently-active RAB placement matches the closure).
        if (allowedEmployeeIds != null)
        {
            if (allowedEmployeeIds.Count == 0)
                q = q.Where(_ => false);
            else
                q = q.Where(r => allowedEmployeeIds.Contains(r.EmployeeID));
        }

        // Individual search fields
        if (!string.IsNullOrWhiteSpace(request.RabId))
            q = q.Where(r => r.RABID == request.RabId.Trim());
        if (!string.IsNullOrWhiteSpace(request.ServiceId))
            q = q.Where(r => r.ServiceId == request.ServiceId.Trim());
        if (!string.IsNullOrWhiteSpace(request.Nid))
            q = q.Where(r => r.NID == request.Nid.Trim());

        // Address location filters
        if (request.DivisionId.HasValue && request.DivisionId.Value > 0)
            q = q.Where(r => r.DivisionId == request.DivisionId.Value);
        if (request.DistrictId.HasValue && request.DistrictId.Value > 0)
            q = q.Where(r => r.DistrictId == request.DistrictId.Value);
        if (request.UpazilaId.HasValue && request.UpazilaId.Value > 0)
            q = q.Where(r => r.UpazilaId == request.UpazilaId.Value);
        if (request.PostOfficeId.HasValue && request.PostOfficeId.Value > 0)
            q = q.Where(r => r.PostOfficeId == request.PostOfficeId.Value);

        // Order: Mother Org → Rank → Corps → Trade, with ServiceId as a final
        // tie-break so rows within the same Mother Org / Rank / Corps / Trade
        // group still have a stable left-to-right read. Each level resolves
        // through CommonCode.SortOrder so curated display order (e.g. higher
        // ranks first) holds regardless of CodeId numbering.
        var ordered = q.OrderBy(r => _db.MotherOrg
                .Where(m => m.OrgId == r.OrgId)
                .Select(m => m.SortOrder)
                .FirstOrDefault())
            .ThenBy(r => _db.CommonCode
                .Where(c => c.CodeId == r.Rank)
                .Select(c => c.SortOrder)
                .FirstOrDefault())
            .ThenBy(r => _db.CommonCode
                .Where(c => c.CodeId == r.Branch)
                .Select(c => c.SortOrder)
                .FirstOrDefault())
            .ThenBy(r => _db.CommonCode
                .Where(c => c.CodeId == r.Trade)
                .Select(c => c.SortOrder)
                .FirstOrDefault())
            .ThenBy(r => r.ServiceId);

        // Resolve display names for the UI scope chip — null when the caller is
        // unrestricted on that axis. The caller's RAW selected nodes (not the
        // descendant closure) drive the chip so what they see matches the
        // exact picks an admin made on identity-user-create — picking "General
        // Br" must show "General Br", not every descendant in the subtree.
        List<string>? accessibleUnitNamesEN = null;
        List<string>? accessibleUnitNamesBN = null;
        if (orgScopeRestricted && rawSelectedRabUnitIds is { Count: > 0 })
        {
            var unitMeta = await _db.CommonCode
                .AsNoTracking()
                .Where(c => rawSelectedRabUnitIds.Contains(c.CodeId))
                .OrderBy(c => c.SortOrder ?? int.MaxValue)
                .ThenBy(c => c.CodeValueEN)
                .Select(c => new { c.CodeValueEN, c.CodeValueBN })
                .ToListAsync(cancellationToken);
            accessibleUnitNamesEN = unitMeta.Select(x => x.CodeValueEN ?? string.Empty).ToList();
            accessibleUnitNamesBN = unitMeta.Select(x => x.CodeValueBN ?? string.Empty).ToList();
        }

        List<string>? accessibleMemberTypeNamesEN = null;
        List<string>? accessibleMemberTypeNamesBN = null;
        if (allowedMemberTypeIds != null)
        {
            var mtMeta = await _db.CommonCode
                .AsNoTracking()
                .Where(c => allowedMemberTypeIds.Contains(c.CodeId))
                .OrderBy(c => c.SortOrder ?? int.MaxValue)
                .ThenBy(c => c.CodeValueEN)
                .Select(c => new { c.CodeValueEN, c.CodeValueBN })
                .ToListAsync(cancellationToken);
            accessibleMemberTypeNamesEN = mtMeta.Select(x => x.CodeValueEN ?? string.Empty).ToList();
            accessibleMemberTypeNamesBN = mtMeta.Select(x => x.CodeValueBN ?? string.Empty).ToList();
        }

        var totalCount = await q.CountAsync(cancellationToken);
        if (totalCount == 0)
            return new AddressLocationReportResult
            {
                Items = new List<AddressLocationReportRow>(),
                TotalCount = 0,
                AccessibleRabUnitNames      = accessibleUnitNamesEN,
                AccessibleRabUnitNamesBN    = accessibleUnitNamesBN,
                AccessibleMemberTypeNames   = accessibleMemberTypeNamesEN,
                AccessibleMemberTypeNamesBN = accessibleMemberTypeNamesBN,
                OrgScopeRestricted          = orgScopeRestricted
            };

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        // 10000 is the hard upper bound — large enough for "All records" on
        // any realistic roster, small enough to keep the SQL query from
        // streaming an enormous payload back if a caller passes an absurd value.
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));
        var rows = await ordered.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);

        var startSer = (page - 1) * take + 1;
        var items = rows.Select((r, i) =>
        {
            var addrParts = new[] { r.HouseRoad, r.AddressAreaEN, r.PostCode }
                .Where(s => !string.IsNullOrWhiteSpace(s));
            var addrPartsBn = new[] { r.HouseRoad, r.AddressAreaBN ?? r.AddressAreaEN, r.PostCode }
                .Where(s => !string.IsNullOrWhiteSpace(s));
            return new AddressLocationReportRow
            {
                Ser = startSer + i,
                OrgName = r.OrgName,
                OrgNameBN = r.OrgNameBN,
                ServiceId = r.ServiceId,
                RABID = r.RABID,
                Rank = r.RankEN,
                RankBN = r.RankBN,
                Corps = r.CorpsEN,
                CorpsBN = r.CorpsBN,
                Trade = r.TradeEN,
                TradeBN = r.TradeBN,
                Name = r.FullNameEN,
                NameBN = r.FullNameBN,
                RABUnit = r.RABUnitEN,
                RABUnitBN = r.RABUnitBN,
                LocationType = r.LocationType == "SpousePermanent" ? "Permanent"
                             : r.LocationType == "SpousePresent" ? "Present"
                             : r.LocationType,
                AddressOwner = r.AddressOwnerEN,
                AddressOwnerBN = r.AddressOwnerBN,
                Division = r.DivisionEN,
                DivisionBN = r.DivisionBN,
                District = r.DistrictEN,
                DistrictBN = r.DistrictBN,
                Upazila = r.UpazilaEN,
                UpazilaBN = r.UpazilaBN,
                PostOffice = r.PostOfficeEN,
                PostOfficeBN = r.PostOfficeBN,
                Address = string.Join(", ", addrParts),
                AddressBN = string.Join(", ", addrPartsBn),
                // Raw EmployeeInfo.PostingStatus passed through — frontend
                // maps the code ("Servings"/"ExMember"/"PendingForJoining"/
                // "Pending"/"Supernumerary") to a user-facing label.
                Status = r.PostingStatus,
            };
        }).ToList();

        return new AddressLocationReportResult
        {
            Items = items,
            TotalCount = totalCount,
            AccessibleRabUnitNames      = accessibleUnitNamesEN,
            AccessibleRabUnitNamesBN    = accessibleUnitNamesBN,
            AccessibleMemberTypeNames   = accessibleMemberTypeNamesEN,
            AccessibleMemberTypeNamesBN = accessibleMemberTypeNamesBN,
            OrgScopeRestricted          = orgScopeRestricted
        };
    }

    private static async Task<ScopedReportResult<GenericReportRow>> ProjectGenericReportAsync(
        IQueryable<ReportWingsView> query,
        ReportPaginationRequest pagination,
        ReportAccessibleScope scope,
        CancellationToken cancellationToken)
    {
        var totalCount = await query.CountAsync(cancellationToken);
        if (totalCount == 0)
            return new ScopedReportResult<GenericReportRow> { Items = new(), TotalCount = 0, Scope = scope };
        var pg = pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        // 10000 is the hard upper bound — large enough for "All records" on
        // any realistic roster, small enough to keep the SQL query from
        // streaming an enormous payload back if a caller passes an absurd value.
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));
        var rows = await query.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);
        var startSer = (page - 1) * take + 1;
        var items = rows.Select((r, i) => new GenericReportRow
        {
            Ser = startSer + i,
            OrgName = r.OrgName,
            OrgNameBN = r.OrgNameBN,
            ServiceId = r.ServiceId,
            Rank = r.Rank,
            RankBN = r.RankBN,
            Corps = r.Corps,
            CorpsBN = r.CorpsBN,
            Trade = r.Trade,
            TradeBN = r.TradeBN,
            Name = r.Name,
            NameBN = r.NameBN,
            PresentUnit = r.PresentUnit,
            PresentUnitBN = r.PresentUnitBN,
            Rmks = r.Rmks
        }).ToList();
        return new ScopedReportResult<GenericReportRow> { Items = items, TotalCount = totalCount, Scope = scope };
    }

    public async Task<ScopedReportResult<MemberTypeServingReportRow>> GetMemberTypeServingReportAsync(
        MemberTypeServingReportRequest request,
        string? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var scopeCtx = await ResolveReportScopeAsync(currentUserId, cancellationToken);
        // Member-type-serving is inherently a "Servings" report — caller hard-codes
        // PostingStatus and there's no status dropdown. Skip the Servings override
        // line we use in scope-aware reports with a configurable status filter.

        var q = _db.VwReportMemberTypeServing.AsNoTracking().AsQueryable();

        // Default to currently-serving members when caller doesn't specify (this is a "serving" report).
        var postingStatus = string.IsNullOrWhiteSpace(request.PostingStatus) ? "Servings" : request.PostingStatus;
        var empIds = GetEmployeeIdsByPostingStatus(postingStatus);
        q = q.Where(v => empIds.Contains(v.EmployeeID));

        if (request.MemberTypeId.HasValue && request.MemberTypeId.Value > 0)
            q = q.Where(v => v.MemberTypeId == request.MemberTypeId.Value);
        if (request.RabUnitId.HasValue && request.RabUnitId.Value > 0)
            q = q.Where(v => v.RabUnitId == request.RabUnitId.Value);
        if (request.RabWingId.HasValue && request.RabWingId.Value > 0)
            q = q.Where(v => v.RabWingId == request.RabWingId.Value);
        if (request.OrgId.HasValue && request.OrgId.Value > 0)
            q = q.Where(v => v.OrgId == request.OrgId.Value);
        if (request.RankId.HasValue && request.RankId.Value > 0)
            q = q.Where(v => v.RankId == request.RankId.Value);

        if (DateOnly.TryParse(request.JoiningInRabFrom, out var jFrom))
            q = q.Where(v => v.JoiningInRab != null && v.JoiningInRab.Value >= jFrom);
        if (DateOnly.TryParse(request.JoiningInRabTo, out var jTo))
            q = q.Where(v => v.JoiningInRab != null && v.JoiningInRab.Value <= jTo);

        if (DateOnly.TryParse(request.ServiceHistoryFrom, out var sFrom))
            q = q.Where(v => v.DateOfJoinInPresentUnit != null && v.DateOfJoinInPresentUnit.Value >= sFrom);
        if (DateOnly.TryParse(request.ServiceHistoryTo, out var sTo))
            q = q.Where(v => v.DateOfJoinInPresentUnit != null && v.DateOfJoinInPresentUnit.Value <= sTo);

        if (scopeCtx.AllowedEmployeeIds != null)
        {
            if (scopeCtx.AllowedEmployeeIds.Count == 0) q = q.Where(_ => false);
            else { var ids = scopeCtx.AllowedEmployeeIds; q = q.Where(v => ids.Contains(v.EmployeeID)); }
        }
        if (scopeCtx.AllowedMemberTypeIds != null)
        {
            var mtIds = scopeCtx.AllowedMemberTypeIds;
            q = q.Where(v => _db.EmployeeInfo.Any(e => e.EmployeeID == v.EmployeeID && e.MemberType != null && mtIds.Contains(e.MemberType.Value)));
        }

        q = q.OrderBy(v => _db.CommonCode
                .Where(c => c.CodeId == v.RankId.Value)
                .Select(c => c.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => _db.MotherOrg
                .Where(m => m.OrgId == v.OrgId.Value)
                .Select(m => m.SortOrder)
                .FirstOrDefault())
            .ThenBy(v => v.ServiceId);

        var totalCount = await q.CountAsync(cancellationToken);
        if (totalCount == 0)
            return new ScopedReportResult<MemberTypeServingReportRow> { Items = new(), TotalCount = 0, Scope = scopeCtx.Scope };

        var pg = request.Pagination ?? new ReportPaginationRequest();
        var page = Math.Max(1, pg.page_no);
        // 10000 is the hard upper bound — large enough for "All records" on
        // any realistic roster, small enough to keep the SQL query from
        // streaming an enormous payload back if a caller passes an absurd value.
        var take = Math.Max(1, Math.Min(10000, pg.row_per_page));
        var rows = await q.Skip((page - 1) * take).Take(take).ToListAsync(cancellationToken);

        var startSer = (page - 1) * take + 1;
        var items = rows.Select((r, i) => new MemberTypeServingReportRow
        {
            Ser = startSer + i,
            OrgName = r.OrgName,
            OrgNameBN = r.OrgNameBN,
            ServiceId = r.ServiceId,
            Rank = r.Rank,
            RankBN = r.RankBN,
            Corps = r.Corps,
            CorpsBN = r.CorpsBN,
            Trade = r.Trade,
            TradeBN = r.TradeBN,
            Name = r.Name,
            NameBN = r.NameBN,
            PresentUnit = r.PresentUnit,
            PresentUnitBN = r.PresentUnitBN,
            JoiningInRab = r.JoiningInRab?.ToString("yyyy-MM-dd"),
            DateOfJoinInPresentUnit = r.DateOfJoinInPresentUnit?.ToString("yyyy-MM-dd"),
            Rmks = r.Rmks
        }).ToList();

        return new ScopedReportResult<MemberTypeServingReportRow> { Items = items, TotalCount = totalCount, Scope = scopeCtx.Scope };
    }

    // ── Present Status by Mother Org monthly pivot report ──────────────────

    private static readonly string[] MonthNamesEN =
    {
        "January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"
    };

    private static readonly string[] MonthNamesBN =
    {
        "জানুয়ারি", "ফেব্রুয়ারি", "মার্চ", "এপ্রিল", "মে", "জুন",
        "জুলাই", "আগস্ট", "সেপ্টেম্বর", "অক্টোবর", "নভেম্বর", "ডিসেম্বর"
    };

    public async Task<PresentStatusByMotherOrgReportResponse> GetPresentStatusByMotherOrgReportAsync(
        PresentStatusByMotherOrgReportRequest request,
        CancellationToken cancellationToken = default)
    {
        // Default to current calendar year if not specified
        var fromDate = DateOnly.TryParse(request.FromDate, out var fd)
            ? fd : new DateOnly(DateTime.Today.Year, 1, 1);
        var toDate = DateOnly.TryParse(request.ToDate, out var td)
            ? td : new DateOnly(DateTime.Today.Year, 12, 31);

        var fromParam = new Microsoft.Data.SqlClient.SqlParameter("@FromDate", System.Data.SqlDbType.Date)
            { Value = fromDate.ToDateTime(TimeOnly.MinValue) };
        var toParam = new Microsoft.Data.SqlClient.SqlParameter("@ToDate", System.Data.SqlDbType.Date)
            { Value = toDate.ToDateTime(TimeOnly.MinValue) };
        var postingParam = new Microsoft.Data.SqlClient.SqlParameter("@PostingStatus", System.Data.SqlDbType.NVarChar, 200)
            { Value = string.IsNullOrWhiteSpace(request.PostingStatus) ? DBNull.Value : request.PostingStatus };
        var statusTypeParam = new Microsoft.Data.SqlClient.SqlParameter("@PresentStatusType", System.Data.SqlDbType.NVarChar, 200)
            { Value = string.IsNullOrWhiteSpace(request.PresentStatusType) ? DBNull.Value : request.PresentStatusType };

        var flat = await _db.SpReportPresentStatusByMotherOrg
            .FromSqlRaw(
                "EXEC dbo.sp_ReportPresentStatusByMotherOrg @FromDate, @ToDate, @PostingStatus, @PresentStatusType, @OrganizationIds",
                fromParam, toParam, postingParam, statusTypeParam, OrganizationParameter())
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        // Columns — all mother orgs (CROSS JOIN guarantees they're all present)
        var columns = flat
            .Select(r => new { r.MotherOrgId, r.MotherOrgNameEN, r.MotherOrgNameBN, r.MotherOrgSortOrder })
            .DistinctBy(r => r.MotherOrgId)
            .OrderBy(r => r.MotherOrgSortOrder)
            .Select(r => new PresentStatusMotherOrgColumn
            {
                OrgId = r.MotherOrgId,
                OrgNameEN = r.MotherOrgNameEN ?? "Unknown",
                OrgNameBN = r.MotherOrgNameBN ?? "অজানা"
            })
            .ToList();

        // Rows — one per month, ordered chronologically
        var monthGroups = flat
            .GroupBy(r => new { r.MonthNumber, r.DatedYear })
            .OrderBy(g => g.Key.DatedYear).ThenBy(g => g.Key.MonthNumber);

        var rows = new List<PresentStatusByMotherOrgRow>();
        foreach (var grp in monthGroups)
        {
            var counts = new Dictionary<int, int>();
            var rowTotal = 0;
            foreach (var item in grp)
            {
                counts[item.MotherOrgId] = item.EmpCount;
                rowTotal += item.EmpCount;
            }

            rows.Add(new PresentStatusByMotherOrgRow
            {
                MonthNumber = grp.Key.MonthNumber,
                Year = grp.Key.DatedYear,
                MonthLabelEN = $"{MonthNamesEN[grp.Key.MonthNumber - 1]} {grp.Key.DatedYear}",
                MonthLabelBN = $"{MonthNamesBN[grp.Key.MonthNumber - 1]} {grp.Key.DatedYear}",
                Counts = counts,
                Total = rowTotal
            });
        }

        // Column totals and grand total
        var columnTotals = new Dictionary<int, int>();
        foreach (var col in columns)
        {
            columnTotals[col.OrgId] = rows.Sum(r => r.Counts.GetValueOrDefault(col.OrgId, 0));
        }
        var grandTotal = rows.Sum(r => r.Total);

        return new PresentStatusByMotherOrgReportResponse
        {
            Columns = columns,
            Rows = rows,
            ColumnTotals = columnTotals,
            GrandTotal = grandTotal
        };
    }

    // ── Present Status Unit Wise monthly pivot report ──────────────────────

    public async Task<PresentStatusUnitWiseReportResponse> GetPresentStatusUnitWiseReportAsync(
        PresentStatusUnitWiseReportRequest request,
        CancellationToken cancellationToken = default)
    {
        var fromDate = DateOnly.TryParse(request.FromDate, out var fd)
            ? fd : new DateOnly(DateTime.Today.Year, 1, 1);
        var toDate = DateOnly.TryParse(request.ToDate, out var td)
            ? td : new DateOnly(DateTime.Today.Year, 12, 31);

        var fromParam = new Microsoft.Data.SqlClient.SqlParameter("@FromDate", System.Data.SqlDbType.Date)
            { Value = fromDate.ToDateTime(TimeOnly.MinValue) };
        var toParam = new Microsoft.Data.SqlClient.SqlParameter("@ToDate", System.Data.SqlDbType.Date)
            { Value = toDate.ToDateTime(TimeOnly.MinValue) };
        var postingParam = new Microsoft.Data.SqlClient.SqlParameter("@PostingStatus", System.Data.SqlDbType.NVarChar, 200)
            { Value = string.IsNullOrWhiteSpace(request.PostingStatus) ? DBNull.Value : request.PostingStatus };
        var presentStatusTypeParam = new Microsoft.Data.SqlClient.SqlParameter("@PresentStatusType", System.Data.SqlDbType.NVarChar, 200)
            { Value = string.IsNullOrWhiteSpace(request.PresentStatusType) ? DBNull.Value : request.PresentStatusType };
        var rabUnitParam = new Microsoft.Data.SqlClient.SqlParameter("@RabUnitId", System.Data.SqlDbType.Int)
            { Value = request.RabUnitId.HasValue ? request.RabUnitId.Value : (object)DBNull.Value };

        var flat = await _db.SpReportPresentStatusUnitWise
            .FromSqlRaw(
                "EXEC dbo.sp_ReportPresentStatusUnitWise @FromDate, @ToDate, @PostingStatus, @PresentStatusType, @RabUnitId, @OrganizationIds",
                fromParam, toParam, postingParam, presentStatusTypeParam, rabUnitParam, OrganizationParameter())
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        // Month columns (CROSS JOIN guarantees all months are present)
        var monthColumns = flat
            .Select(r => new { r.MonthNumber, r.DatedYear })
            .DistinctBy(r => new { r.MonthNumber, r.DatedYear })
            .OrderBy(r => r.DatedYear).ThenBy(r => r.MonthNumber)
            .Select(r => new PresentStatusUnitWiseMonthColumn
            {
                MonthNumber = r.MonthNumber,
                Year = r.DatedYear,
                LabelEN = MonthNamesEN[r.MonthNumber - 1],
                LabelBN = MonthNamesBN[r.MonthNumber - 1]
            })
            .ToList();

        // Rows — one per unit, ordered by UnitSortOrder
        var unitGroups = flat
            .GroupBy(r => new { r.UnitId, r.UnitNameEN, r.UnitNameBN, r.UnitSortOrder, r.UnitType })
            .OrderBy(g => g.Key.UnitSortOrder).ThenBy(g => g.Key.UnitId);

        var rows = new List<PresentStatusUnitWiseRow>();
        foreach (var grp in unitGroups)
        {
            var counts = new Dictionary<int, int>();
            var rowTotal = 0;
            foreach (var item in grp)
            {
                counts[item.MonthNumber] = item.EmpCount;
                rowTotal += item.EmpCount;
            }

            rows.Add(new PresentStatusUnitWiseRow
            {
                UnitId = grp.Key.UnitId,
                UnitNameEN = grp.Key.UnitNameEN ?? "Unknown",
                UnitNameBN = grp.Key.UnitNameBN ?? "অজানা",
                UnitType = grp.Key.UnitType ?? "Unit",
                Counts = counts,
                Total = rowTotal
            });
        }

        // Month totals and grand total
        var monthTotals = new Dictionary<int, int>();
        foreach (var mc in monthColumns)
        {
            monthTotals[mc.MonthNumber] = rows.Sum(r => r.Counts.GetValueOrDefault(mc.MonthNumber, 0));
        }
        var grandTotal = rows.Sum(r => r.Total);

        return new PresentStatusUnitWiseReportResponse
        {
            MonthColumns = monthColumns,
            Rows = rows,
            MonthTotals = monthTotals,
            GrandTotal = grandTotal
        };
    }

}
