# Plan: Role-based Special View for Member Profile Remarks

Date: 2026-11-14

Status: Implemented in source; database deployment remains manual.

Updated requirement (2026-11-14): Special View is editable on every menu row. Any signed-in user can save permissions from this page; no extra permission-management check is applied. Column bulk toggles and row All include Special View. Member-profile visibility still uses the saved `MemberProfileSensitiveInfo` action grant.

## 1. Requested behavior

Add a **Special View** option to `/identity/role-menu-permission`. Configure it per role and use one effective permission for both sensitive areas on `/members/profile/:employeeId`, including `/members/profile/59193`.

| Profile content | Special View = true | Special View = false or unavailable |
|---|---|---|
| Additional Remarks | Keep existing behavior | Keep existing behavior |
| New Confidential Remarks table, immediately after Additional Remarks | Show the table and its records | Hide the complete section, including heading and empty message |
| SRB Service Information: Remarks column | Show column heading and values | Hide the entire column, including heading and cells |
| Remaining SRB Service Information columns and records | Visible under existing profile access rules | Visible under existing profile access rules |

Special View does not grant profile navigation, employee access, or create/update/delete permission. Existing access checks still apply. Missing permissions default to false, including for administrators until explicitly assigned.

Interpretation: “both will hide” refers to the confidential table and the service Remarks column, not the full service table. Apply the service-column rule to both present and previous RAB/SRB service sections wherever a profile separates them.

## 2. Findings from the current code

- `ROFIMS-Frontend/src/app.routes.ts` maps **`members/profile/:employeeId` to `ExMemberProfile`**, also used by `ex-members/profile/:employeeId`. The separately routed serving profile uses `ServingMemberProfile`.
- `role-menu-permission.ts/.html` currently supports four flags: `canView`, `canInsert`, `canUpdate`, and `canDelete`. Single-row saves, column bulk updates, and row “All” use these flags explicitly.
- The backend `RoleMenuPermission` entity and `UserMenuViewModel` also contain only those four flags.
- `UserMenuService` reads menu permissions from localStorage. `GetUserMenus/{roleId}` returns visible menus with View access and their ancestors; it is not a reliable source for a hidden permission action.
- Confidential remarks already use **`AdditionalRemarksInfo` with `IsConfidential = true`**. The existing `/emp-confidential-remarks` component calls `EmpService.getConfidentialRemarksByEmployeeId()` and `AdditionalRemarksInfo/GetConfidentialByEmployeeId/{employeeId}`.
- Ordinary `AdditionalRemarksInfo/GetByEmployeeId/{employeeId}` already filters to `!IsConfidential`. Preserve that separation.
- Service history comes from `PreviousRABServiceInfo/GetViewByEmployeeId/{employeeId}` and `vw_PreviousRABServiceInfo`; sensitive text is the record's `Remarks` property.
- Both profile implementations build PDF/Word table data separately from their HTML templates. Template conditions alone will not cover exports.
- The global `PermissionActionFilter` currently allows GET and query operations without checking menu permission. A new read check must explicitly enforce Special View.

These are source-code findings; no live database or authenticated browser inspection was performed.

## 3. Permission design

### Database and role configuration

1. Add `dbo.RoleMenuPermission.CanSpecialView BIT NOT NULL DEFAULT (0)` through a new rerunnable migration, proposed as `rab.Api/Migrations/Add_ProfileSpecialViewPermission.sql`.
2. Keep every existing role false initially. Do not copy View or CRUD grants into Special View, and do not grant based on role names.
3. Register one dedicated `MenuType.Action` row named **Member Profile Sensitive Information**, with proposed stable `PermissionKey = 'MemberProfileSensitiveInfo'`. Place it under the appropriate existing Members group in the permission matrix. Resolve the parent from actual menu data during implementation; do not hardcode a production menu ID.
4. Give this action no navigation route or sidebar link. The action remains available in the permission administration matrix even if it is excluded from sidebar menus.
5. On the matrix, add the **Special View** column. Enable its checkbox on every menu row, as requested. Explain its scope with a tooltip: “Show confidential remarks and SRB service remarks in member profiles.”
6. Keep ordinary CRUD bulk toggles from changing this flag. An explicit Special View bulk toggle, if provided, only affects applicable rows. For the dedicated action, disable irrelevant CRUD controls; its row “All” must explicitly include its applicable Special View flag.

The one dedicated action avoids ambiguous grants from multiple list-menu rows when the same profile can be opened through different routes.

### Backend permission contract

- Add `CanSpecialView` to `rab.Model/Models/RoleMenuPermission.cs`, the EF mapping/default configuration where applicable, and `UserMenuViewModel.cs`.
- Carry it through permission insert/update/upsert handlers and the explicit `GetUserMenus` projection. Review generic repository update behavior to verify the new flag persists without resetting the other flags.
- Introduce one shared evaluator for `MemberProfileSensitiveInfo`. Resolve the caller's role from authenticated claims, require active menu and active permission rows, and return false when configuration or role claims are missing. Do not accept a role ID or permission boolean supplied by the browser as authorization.
- Add an authenticated **current-user effective permission** endpoint, for example `RoleMenuPermission/GetMyProfilePermissions`, returning `{ canSpecialView: boolean }`. Query the dedicated action independently of sidebar visibility and existing menu filtering.
- Keep bearer authentication on permission writes. Per the updated requirement, any signed-in user may save the flags without an additional menu grant check.
- For this sensitive permission, initially read current database grants per request. If caching is added, invalidation must happen on permission changes; do not inherit the existing five-minute stale-grant window without revocation handling.

## 4. Protect sensitive API responses

Use the shared evaluator in the API; localStorage and Angular conditions only control presentation.

1. Require Special View before returning confidential records from `AdditionalRemarksInfo/GetConfidentialByEmployeeId`. Return HTTP 403 when the caller is not entitled.
2. Review alternate reads on the same store (`GetAll`, ID lookup, condition lookup) and the confidential report query. Ensure confidential records cannot bypass the same read restriction through those paths. Ordinary additional remarks remain available under their current access rules.
3. For service-history reads used by the profile, project responses into DTOs and return `Remarks = null` or omit that field when Special View is false. Keep other service fields and records available. Do not mutate tracked entities to redact responses.
4. Review raw service-history reads (`GetAll`, key/condition lookup, `GetByEmployeeId`) and report consumers that can return the same remarks. Apply the same sensitive-field rule, while retaining each caller's existing employee/menu access requirements.
5. Reuse existing employee authorization and scoping checks. Special View is an additional field-level gate, not permission to access arbitrary employees.
6. When a service editor receives a redacted DTO, an unrelated save must not overwrite stored remarks with null. Preserve the existing sensitive value server-side when the caller cannot view/edit it, and hide the corresponding editor field. Verify shared forms and inline profile editors as part of this work.

The existing confidential entry screen keeps its CRUD workflow and existing write permissions. Reading confidential content there also requires Special View; having ordinary View or Update alone must not reveal the protected text. Do not add create/edit/delete actions to the new profile table.

## 5. Frontend implementation

### Permission administration and loading

- Extend `RoleMenuPermissionModel`, `MenuPermissionRow`, and `UserMenuModel` with `canSpecialView`; extend other shared permission shapes only where needed.
- Update matrix defaults, tree mapping, single saves, bulk saves, applicable checkbox state, “All” behavior, status indicators, and error rollback. A new flag must survive toggling unrelated CRUD flags.
- Extend `UserMenuService` helpers with a false fallback for missing `canSpecialView`. Fetch the authoritative current-user profile capability when opening a profile rather than relying solely on cached sidebar data.
- Clear sensitive frontend state on role/session changes. Refresh the effective permission on profile entry and before generating a new export. After revocation, clear existing confidential lists and service remark values when the permission refresh completes.
- A loading/error state must hide sensitive content. Previously loaded pages or downloaded files cannot be retroactively recalled; the API must deny/redact subsequent requests immediately after revocation.

### Member profile

Primary files:

- `ROFIMS-Frontend/src/app/Components/Features/ex-members/ex-member-profile/ex-member-profile.ts`
- `ROFIMS-Frontend/src/app/Components/Features/ex-members/ex-member-profile/ex-member-profile.html`
- `ROFIMS-Frontend/src/app/Core/i18n/profile-labels.ts`

Implementation steps:

1. Initialize `canSpecialView = false` and resolve the current-user permission for the profile. Ordinary profile sections can load independently.
2. When granted, load confidential records for the active employee through the existing `EmpService` method. Store them separately from `additionalRemarksList`.
3. Add a read-only **Confidential Remarks** table directly after Additional Remarks and before the next existing section. Use the existing profile styling, serial numbering, safe text interpolation, and English/Bangla labels. Columns: **Ser** and **Confidential Remarks**.
4. Only authorized users see an empty-state message when no confidential records exist. On permission denial, remove the section and clear its state; on another API error, show an appropriate section error rather than claiming there are no records.
5. Conditionally render the SRB service Remarks `<th>` and matching `<td>` together. Adjust empty/loading row `colspan` to match the visible columns.
6. Cancel or ignore old requests on employee/role changes so another employee's confidential data cannot reappear after navigation.
7. Apply the same sensitive visibility rules to `ServingMemberProfile`, which exposes the same service data through `/presently-serving-members/profile/:employeeId`. The shared `ExMemberProfile` update automatically covers `/ex-members/profile/:employeeId`.
8. Inspect `SupernumeraryProfile` for reuse of these sensitive fields; apply the rule if present, without adding an unrelated new section there.

## 6. PDF, Word, and print behavior

- Update each affected profile export builder along with its HTML.
- With permission: include Confidential Remarks directly after Additional Remarks; include the service Remarks column.
- Without permission: omit the confidential section and remove the service Remarks heading and cells from export arrays. Do not insert blank sensitive columns or placeholders containing the values.
- Keep header/cell counts aligned in both modes. Browser print must follow the same template conditions.
- Review the detailed bio-data report (`individual-reports/report-bio-data-full`) because it independently fetches and formats profile data. Ensure protected service remarks cannot be exposed through report configuration or exports. Do not add a new confidential report section outside the requested profile work.

## 7. Acceptance checks

| Scenario | Expected result |
|---|---|
| Role A has Special View; Role B does not | Only Role A sees the confidential section and service Remarks column for the same accessible employee |
| Flag changes and the role matrix reloads | Saved value is retained; other flags are preserved |
| View=true but Special View=false | Ordinary profile and service history remain available; both sensitive areas stay hidden |
| Special View=true but employee/profile access is denied | Special View does not bypass that denial |
| No permission row, inactive row/menu, old payload, loading, or lookup failure | Sensitive content defaults to hidden/denied |
| No confidential records with permission=true | Confidential section appears after Additional Remarks with an empty message |
| Direct confidential API call without permission | HTTP 403; alternate queries do not return confidential records |
| Service API call without permission | Service records returned with sensitive remarks redacted |
| Browser localStorage or role ID is tampered with | Server still uses the authenticated caller's actual grants |
| Permission write by a signed-in user without a management menu grant | Save is permitted, as requested |
| PDF, Word, and print for each role | Match profile visibility and maintain valid column alignment |
| Permission revoked during an existing session | Subsequent API reads deny/redact; refresh/export permission checks clear and exclude sensitive content |
| Unrelated inline service edit without Special View | Previously stored remarks remain unchanged |
| English/Bangla and narrow layout | Correct labels, section order, numbering, and table alignment |
| Migration runs twice | No duplicate column, action menu, or grants; all original permissions/data preserved |

During implementation, add focused backend authorization/redaction tests and relevant frontend rendering/export checks. Run `dotnet build rofims/rofims.sln` and `npm run build` in `ROFIMS-Frontend`, plus applicable existing tests. Validate both roles against an accessible test employee; `59193` is the requested example, not a hardcoded application ID.

## 8. Delivery sequence

1. Implement the additive SQL migration and shared permission contract/evaluator.
2. Protect sensitive read responses, including shared editor preservation; retain signed-in access to permission writes.
3. Extend the role permission matrix and current-user permission loading.
4. Implement the profile table, conditional service column, translations, and matching exports.
5. Complete the acceptance checks using two roles and rerun the migration on a database copy.
6. Deploy schema first, then the rebuilt API and frontend. Explicitly enable the dedicated Special View action only for intended roles and refresh their sessions/permissions.

Keep this as a separate permission migration. No changes to `Deploy_NewJoineeRemarkRouting_All.sql`, historical remark classification, joining routing, or remark storage structure are required for this feature.
