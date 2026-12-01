# Recipe — Apply access scope + scope chip + landscape exports to a report

This recipe applies the same access-control / chip / export treatment we
landed on `report-address-location` and `report-member-appointment` to any
remaining report under `/employee-reports`. The shared backend types
(`ReportAccessibleScope`, `ScopedReportResult<T>`) and the
`ResolveReportScopeAsync` helper on `ReportQuery` already exist — every
report just plugs into them.

The FE has a matching helper at
`ROFIMS-Frontend/src/app/Components/Features/employee-reports/report-scope.helper.ts`
that exposes `unitScopeLine`, `memberTypeScopeLine`, `statusLocked`, and
`buildScopeExportLines`.

The pattern is roughly **6 edits per report** (4 backend, 2 FE). Below is
the exact diff template — substitute the report name everywhere `Xxx`
appears.

---

## Backend (in `rofims/`)

### 1. `rab.Interface/Interfaces/IReportQuery.cs` — change return type + add `currentUserId`

```diff
-Task<(List<XxxReportRow> Items, int TotalCount)> GetXxxReportAsync(
-    XxxReportRequest request,
-    CancellationToken cancellationToken = default);
+Task<ScopedReportResult<XxxReportRow>> GetXxxReportAsync(
+    XxxReportRequest request,
+    string? currentUserId,
+    CancellationToken cancellationToken = default);
```

### 2. `rab.Repository/Repositories/ReportQuery.cs` — apply scope inside the method

Three changes inside `GetXxxReportAsync`:

```diff
 public async Task<ScopedReportResult<XxxReportRow>> GetXxxReportAsync(
-    XxxReportRequest request,
-    CancellationToken cancellationToken = default)
+    XxxReportRequest request,
+    string? currentUserId,
+    CancellationToken cancellationToken = default)
 {
+    var scopeCtx = await ResolveReportScopeAsync(currentUserId, cancellationToken);
+    if (scopeCtx.Scope.OrgScopeRestricted)
+        request.PostingStatus = "Servings";   // (skip this line if the request has no PostingStatus)
+
     var q = _db.VwReportXxx.AsNoTracking();
     // …existing filter chain unchanged…
+
+    if (scopeCtx.AllowedEmployeeIds != null)
+    {
+        if (scopeCtx.AllowedEmployeeIds.Count == 0) q = q.Where(_ => false);
+        else { var ids = scopeCtx.AllowedEmployeeIds; q = q.Where(v => ids.Contains(v.EmployeeID)); }
+    }
+    if (scopeCtx.AllowedMemberTypeIds != null)
+    {
+        var mtIds = scopeCtx.AllowedMemberTypeIds;
+        q = q.Where(v => _db.EmployeeInfo
+            .Any(e => e.EmployeeID == v.EmployeeID && e.MemberType != null && mtIds.Contains(e.MemberType.Value)));
+    }

     // …ordering, pagination, mapping unchanged…
-    return (items, totalCount);
+    return new ScopedReportResult<XxxReportRow>
+    {
+        Items = items,
+        TotalCount = totalCount,
+        Scope = scopeCtx.Scope
+    };
 }
```

For the two zero-row early returns in that method:
```diff
-    return (new List<XxxReportRow>(), 0);
+    return new ScopedReportResult<XxxReportRow>
+    {
+        Items = new List<XxxReportRow>(),
+        TotalCount = 0,
+        Scope = scopeCtx.Scope
+    };
```

### 3. `rab.Query/EmployeeInfo/GetXxxReport.cs` — add `CurrentUserId` to the MediatR record

```diff
-public record GetXxxReportRequest(XxxReportRequest Request)
-    : IRequest<(List<XxxReportRow> Items, int TotalCount)>;
+public record GetXxxReportRequest(XxxReportRequest Request)
+    : IRequest<ScopedReportResult<XxxReportRow>>
+{
+    public string? CurrentUserId { get; init; }
+}
```

### 4. `rab.Handler/EmployeeInfo/GetXxxReportHandler.cs` — change generic + forward CurrentUserId

```diff
-public class GetXxxReportHandler
-    : IRequestHandler<GetXxxReportRequest, (List<XxxReportRow> Items, int TotalCount)>
+public class GetXxxReportHandler
+    : IRequestHandler<GetXxxReportRequest, ScopedReportResult<XxxReportRow>>
 {
-    public async Task<(List<XxxReportRow> Items, int TotalCount)> Handle(...)
+    public async Task<ScopedReportResult<XxxReportRow>> Handle(...)
     {
-        return await _query.GetXxxReportAsync(request.Request, cancellationToken);
+        return await _query.GetXxxReportAsync(request.Request, request.CurrentUserId, cancellationToken);
     }
 }
```

### 5. `rab.Api/Controllers/EmployeeInfoController.cs` — set CurrentUserId + emit `accessibleScope`

```diff
-var (items, totalCount) = await mediator.Send(new GetXxxReportRequest(request));
+var mediatorReq = new GetXxxReportRequest(request) with { CurrentUserId = GetCurrentUserId() };
+var result = await mediator.Send(mediatorReq);
 var pg = request.Pagination;
-var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pg.row_per_page);
-return Ok(new { datalist = items, pages = new { Rows = totalCount, TotalPages = totalPages } });
+var totalPages = result.TotalCount == 0 ? 0 : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);
+return Ok(new
+{
+    datalist = result.Items,
+    pages = new { Rows = result.TotalCount, TotalPages = totalPages },
+    accessibleScope = new
+    {
+        rabUnitNames        = result.Scope.RabUnitNames,
+        rabUnitNamesBN      = result.Scope.RabUnitNamesBN,
+        memberTypeNames     = result.Scope.MemberTypeNames,
+        memberTypeNamesBN   = result.Scope.MemberTypeNamesBN,
+        orgScopeRestricted  = result.Scope.OrgScopeRestricted
+    }
+});
```

---

## Frontend (in `ROFIMS-Frontend/`)

### 6. `src/app/services/report.service.ts` — switch to the scoped wrapper

```diff
 getXxxReport(params: XxxReportParams)
-: Observable<PagedResponse<XxxReportRow>> {
+: Observable<PagedResponse<XxxReportRow> & { accessibleScope: ReportAccessibleScope | null }> {
   return this.http
-    .post<ReportPagedResponse<XxxReportRow>>(`${this.apiUrl}/GetXxxReport`, params)
-    .pipe(map(normalizePages));
+    .post<ScopedReportPagedResponse<XxxReportRow>>(`${this.apiUrl}/GetXxxReport`, params)
+    .pipe(map(normalizeScopedPages));
 }
```

### 7. `…/report-xxx.component.ts` + `.html` — use the shared helper

Imports:
```ts
import type { ReportAccessibleScope } from '@/models/report.model';
import {
    unitScopeLine, memberTypeScopeLine, statusLocked, buildScopeExportLines,
} from '../report-scope.helper';
```

Component additions:
```ts
accessibleScope: ReportAccessibleScope | null = null;
@Output() scopeChange = new EventEmitter<ReportAccessibleScope | null>();

get unitScopeLine(): string | null { return unitScopeLine(this.accessibleScope, this.lang); }
get memberTypeScopeLine(): string | null { return memberTypeScopeLine(this.accessibleScope, this.lang); }
get statusLocked(): boolean { return statusLocked(this.accessibleScope); }
```

In the `load()` subscribe `next`:
```ts
this.accessibleScope = res.accessibleScope ?? null;
this.scopeChange.emit(this.accessibleScope);
```

In `exportAs(...)`:
```ts
const { preDateLines, filterLines } = buildScopeExportLines(
    this.accessibleScope, this.lang, this.appliedFilterLines
);
const config = {
    title: this.reportTitle, lang: this.lang, columns, rows,
    showPageNumbers: true,
    landscape: true,
    preDateLines,
    filterLines,
};
```

In the `.html`, inside `.report-header-title-block`:
```html
<div class="report-main-title">{{ reportTitle }}</div>
@if (unitScopeLine) {
    <div class="report-scope-line">{{ unitScopeLine }}</div>
}
<div class="report-date-line">{{ dateLine }}</div>
@if (memberTypeScopeLine) {
    <div class="report-scope-line">{{ memberTypeScopeLine }}</div>
}
@if (appliedFilterLines.length > 0) {
    <div class="report-filter-summary">…unchanged…</div>
}
```

If the component owns a PostingStatus dropdown, add `[disabled]="statusLocked"`
plus the hint:
```html
@if (statusLocked) {
    <small class="ds-field-hint">Locked to Presently Serving — your access scope is restricted.</small>
}
```

The `.report-scope-line` and `.ds-field-hint` styles already live in
`report-theme-common.scss` — no per-component `.scss` change needed.

---

## Reports remaining (not yet wired)

1. report-batch-course
2. report-education
3. report-mother-org
4. report-officer-type
5. report-rab-unit
6. report-wings
7. report-blood-group
8. report-personal-qualification
9. report-professional-qualification
10. report-special-qualification
11. report-rab-rank
12. report-corps
13. report-trade
14. report-family-occupation
15. report-member-type-serving
16. report-present-status-by-mother-org
17. report-present-status-unit-wise
18. report-unit-duration-nominal-roll
19. report-long-stay-nominal-roll
20. report-stay-after-reliever-joined
21. report-deceased

(plus `report-supernumerary` and `report-pending-inter-posting` which use
different backend services — those already have their own access scoping;
they need FE-only updates: scope chip + landscape exports.)

Reports 1–14 each follow the recipe above with no special cases. Reports
15–21 use the same recipe but their query methods may have more than one
inline filter chain, so the scope filter goes in each chain.

The embedded reports (1–13 are children of
`employee-reports.component.ts`) share a single PostingStatus dropdown
in the parent. Once they all emit `scopeChange`, wire the parent to listen
and `[disabled]` its own dropdown when any child reports
`orgScopeRestricted: true`.
