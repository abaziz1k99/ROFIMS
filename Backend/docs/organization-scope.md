# Organization scope

The user management page now supports **All organizations** or **Specific organizations** with a searchable multiselect. Saved selections, including inactive organizations, reload when editing. Specific requires at least one organization. Existing accounts without grants remain All.

## Membership and permissions

Organization membership follows `EmployeeInfo.LastMotherUnit -> MotherOrg -> (ParentOrg ?? OrgId)`, matching the employee service overview. `EmployeeInfo.OrgId` is not used to authorize membership. Organization selections are ORed together; the resulting restriction is ANDed with existing unit, member-type, and operation permissions. Mother-organization scope alone does not force serving-only reports.

A saved restriction with no active root organizations denies employee data. Failed scope lookup does not fall back to All. Grants are resolved from the database for each authenticated request, rather than stored in JWT claims. Background report generation reloads the initiating user's current grants.

## Storage and account management

`IdentityUserOrganizationAccess` stores root organization IDs and actor/time fields, with a unique user/organization index and restrictive foreign keys. No grant rows means All, including future organizations. Specific remains a fixed allowlist.

`OrganizationScopeService` implements validation, loading, and replacement directly on the Identity context. This intentionally replaces the proposed separate command/repository layers: user creation and requested grants share a single `UserManager.CreateAsync` save, so a failed grant insert rolls back the account. Updating grants uses one Identity save; omitted organization fields preserve existing grants. Existing member/unit settings still use their existing independent requests and partial-success messages.

The API under `rab/api/IdentityUserOrganizationAccess` exposes `GetByUserId`, `GetAllByUser`, `GetMyScope`, and `SetAccesses`. Management actions retain existing role-based account permissions; restricted managers cannot grant All or organizations outside their own saved scope. New selections must be active roots. Existing inactive grants can be retained or explicitly removed.

## Enforcement inventory

| Surface | Enforcement |
| --- | --- |
| Employee lists, profiles, related tables and employee views | Request-scoped EF SQL filters applied before paging/counting; existing access predicates remain in place. |
| Employee and related writes | Save-time visibility checks on stored keys; validate proposed organization/employee/parent references, including detached updates. |
| Notesheets, posting drafts/orders, movement, general office orders | Ownership view indexes participating employees; a restricted reader must be allowed every indexed employee. Linked child rows also require parent scope. Own empty drafts remain accessible. |
| Employee files and leave attachments | Ownership index covers employee-document references, leave attachments, and notesheet JSON file references. Shared files require all indexed employees to be visible. |
| Brief profiles, signatory snapshots, leave body raw SQL | Explicit scoped checks before SQL that bypasses EF filters. |
| Posting employee procedures | Explicit whole-parent scope check before execution; EF filters are suppressed only for those guarded, noncomposable EXEC queries. |
| Employee processing history | Scoped employee guard and visible-notesheet filtering. |
| External face service | Scope checks before employee operations; recognition removes invisible candidates and suppresses out-of-scope matches. |
| Reports, exports, aggregate statistics | Shared EF employee filters plus organization parameter in both present-status procedures; background reports resolve current initiator scope. Separate organization metadata appears in export scope headers. |
| Notifications | Recipient-specific grants checked before delivery; old employee notifications filtered on reads. General notifications remain global. |
| Existing SignalR sessions | Local user connections disconnected on a grant change; current scope reloaded on hub invocation. |
| Global setup data | Mother-organization/unit/rank definitions remain available for authorized setup and scope selection. |

## Database deployment

Apply these idempotent SQL files **before starting the new API**:

1. `rab.Data/Sql/IdentityUserOrganizationAccess.sql`
2. `rab.Data/Sql/vw_OrganizationDocumentSubject.sql`
3. `rab.Data/Sql/sp_ReportPresentStatusByMotherOrg.sql`
4. `rab.Data/Sql/sp_ReportPresentStatusUnitWise.sql`

The view depends on the existing employee-document reference view and workflow tables. All four scripts were applied to the local `rofims` database during implementation. No grants were seeded for existing accounts. Deploy backend before frontend. Restart the API and refresh the browser to load the changes.

Keep the table if rolling back code: older binaries do not enforce organization grants. Connection disconnection is local to the API process; a deployment with multiple API instances needs shared connection invalidation for immediate hub disconnect across instances. Request and hub-invocation checks still reload current grants.

## Verification

Backend tests cover SQL generation for all filtered models, context isolation, conflicting LastMotherUnit/OrgId fixtures, parent/child mixed-organization notesheets, detached write rejection, inactive restrictions, grant clearing/delegation, and rollback when a new user's grant insert fails. SQL integration tests use rolled-back transactions and require `ROFIMS_IP_BINDING_TEST_DB` pointing to a migrated disposable/local SQL Server database.

```powershell
$env:ROFIMS_IP_BINDING_TEST_DB = 'Server=.;Database=rofims;Integrated Security=True;Encrypt=False;MultipleActiveResultSets=True'
dotnet test rab.Api.Tests/rab.Api.Tests.csproj -m:1 /p:UseSharedCompilation=false
```

Frontend focused tests cover restored selections, inactive names, response casing, stale edit requests, empty Specific validation, outgoing payloads, and failed lookups, together with existing IP-edit regressions:

```text
npm run test:organization-scope
ng build
```

Use Node 22.18 or another version supported by the installed Angular CLI. Build output has existing dependency/style warnings.

Manual acceptance remains: sign in as a restricted account, check known matching/nonmatching employees across an allowed/disallowed RAB unit, generate reports/downloads, and verify organization selections after creating/editing users. Automated checks do not replace this production-data acceptance pass.

Verified locally: **45/45 backend tests**, including SQL integration; **8/8 focused frontend tests**; production Angular build; full .NET solution build (existing warnings, zero errors).

## Employee search and direct-ID entry pages

`EmployeeLookupScope` applies the same member-type allowlist and unit descendant closure to `EmployeeInfo/GetAll`, `GetFilteredByKeysAsyn`, `GetOnConditionAsyn`, both identifier-search endpoints, search display information, and brief-profile lookup. The existing organization EF filter remains part of the same query. This closes the direct `emp-personal-service-info?id=...` path that previously skipped unit access, and makes member-type enforcement independent of a browser cache. An empty member-type allowlist denies access; All units leaves organization/member restrictions in place. The existing serving-only behavior for restricted unit searches is retained.

Denied direct-ID lookups clear the previous employee, hide the entry tabs, and show an unavailable/permission message. Older responses cannot restore a previously selected employee after a later request is denied. No additional SQL deployment is required for this correction.
