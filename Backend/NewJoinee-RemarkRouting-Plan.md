# Plan: New Joinee Remark Type and Routing at Joining

Date: 2026-11-13

Status: Proposed implementation plan; no application or database changes made.

## 1. Requested behavior

On `/new-joinee-sending-notesheet`, keep the existing per-member Remark input and add a Remark Type dropdown beside it:

| Display label | API/database value | Effect when the member joins |
|---|---|---|
| `-` (None; default) | `null` | No automatic copy of the sending remark |
| Request Posting | `RequestPosting` | Copy the sending remark into the newly created RAB history record's `Remarks` |
| Confidential Remark | `ConfidentialRemark` | Insert the sending remark into the existing confidential remark store |

The user can change either selection back to `-` without deleting the written text. A selected type requires nonblank text. The dropdown is per member, including when several members are sent together.

The destination write happens only after notesheet approval, posting/office order approval, and successful joining from `/posting/pending-posting-joining`. Sending, generating a document, and approving a document must not create history/confidential remark entries.

Scope: the new joinee / **NewPosting** flow. Shared joining code also serves InterPosting; its existing remark behavior must continue without applying an old new-joinee remark to a later inter-posting.

## 2. Findings in the current code

- [new-joinee-sending-notesheet.html](../ROFIMS-Frontend/src/app/Components/Features/new-joinee-sending-notesheet/new-joinee-sending-notesheet.html) edits `row.sendingRemark`. Both single send and multi-select send in the matching TypeScript file call `EmployeeListService.setIsSendingNotesheetStatus` for each member.
- [SetIsSendingNotesheetStatusHandler.cs](rab.Handler/EmployeeInfo/SetIsSendingNotesheetStatusHandler.cs) saves that text in `EmployeeInfo.SendingRemark`. There is currently no type field. The separate bulk-status endpoint currently handles inter-posting remarks; this screen does not use it.
- [DraftPostingDetail.cs](rab.Model/Models/DraftPostingDetail.cs) has `Remarks`, which is a separate, editable draft/notesheet remark. Sending remarks are currently read from the employee through `vw_EmployeeList`, `sp_GetDraftPostingEmployees`, and posting-order views. They are not a stable copy belonging to a particular posting process.
- Notesheet preview combines the sending remark and draft remark. Posting-order generation/preview also uses the sending remark. These readers must follow the same saved copy to avoid changing old documents when an employee's current remark changes.
- [ApproveNoteSheetInfoHandler.cs](rab.Handler/NoteSheetInfo/ApproveNoteSheetInfoHandler.cs) creates `PostingReceive` records after final notesheet approval. [PostingOrderService.cs](rab.Repository/Repositories/PostingOrderService.cs) also creates missing receive records during order creation. Both paths need the new fields.
- [ReceivePostingMembersHandler.cs](rab.Handler/PostingReceive/ReceivePostingMembersHandler.cs) currently copies the receive-dialog `item.Remarks` into both `PostingReceive.Remarks` and the new `PreviousRABServiceInfo.Remarks`. It does not route `SendingRemark`. It loads pending receive IDs without an explicit approved-order check in this handler.
- The existing confidential store is **`AdditionalRemarksInfo` with `IsConfidential = true`**, not a separate physical confidential table. Its confidential employee query already filters on this flag.
- There is a length mismatch: sending remarks and receive remarks allow 500 characters, RAB history remarks allow 450, and additional remarks allow 2,000. Resolve this before enabling routing.

## 3. Business rules and proposed defaults

1. Keep the sending remark, its routing type, the editable draft remark, and the joining-dialog remark as separate concepts. Only the **sending remark** is routed by this feature.
2. `-` clears routing only. It does not clear the remark or remove it from the notesheet.
3. Preserve the existing notesheet/order remark presentation. In this plan, “Confidential Remark” selects the eventual employee-record destination; it does not introduce new document visibility rules. If confidential text must also be hidden from printed notesheets/orders, that requires an explicit separate display/access decision before implementation.
4. Allow correcting text/type before sending. Also provide correction on an editable NewPosting draft before notesheet submission; the sending screen currently disables rows already in process. After submission, lock this metadata with the document. Returned documents may be corrected through the existing authorized edit/resubmission flow; approval must cover the corrected values.
5. Once joined, do not let a sending/draft edit rewrite the historical remark or confidential entry. Any later correction uses existing authorized history/confidential editing.
6. Legacy and omitted types mean `None`. Do not infer a type from text and do not create retrospective confidential/history remarks for already joined members.
7. Preserve the joining-dialog remark independently in `PostingReceive.Remarks`. For RAB history, use the composition rule below so existing functionality is retained.

### RAB history composition

| Saved sending type | New `PreviousRABServiceInfo.Remarks` | New `AdditionalRemarksInfo` row |
|---|---|---|
| None / legacy | Joining-dialog remark only, as today | None |
| RequestPosting | Sending remark; append a distinct joining remark on a new line as `Joining: ...` when present | None |
| ConfidentialRemark | Joining-dialog remark only | Sending remark, `IsConfidential = true` |

Do not include the confidential sending text in history remarks, receive-dialog remarks, general additional remarks, or public status messages. For RequestPosting, avoid repeating an identical joining remark. Widen history `Remarks` to `NVARCHAR(2000)` and align EF/view/frontend limits so two 500-character inputs plus a label fit without truncation. Preserve Unicode/Bangla text.

## 4. Database and data ownership

Use explicit string values with nullable columns and check constraints permitting only `RequestPosting`, `ConfidentialRemark`, or NULL. Do not use a boolean: it cannot represent all three choices clearly.

| Table | Proposed change | Purpose |
|---|---|---|
| `EmployeeInfo` | `SendingRemarkType NVARCHAR(30) NULL` | Current sending-screen selection, paired with the existing text |
| `DraftPostingDetail` | `SendingRemark NVARCHAR(500) NULL`, `SendingRemarkType NVARCHAR(30) NULL`, `SendingRemarkCapturedAt DATETIMEOFFSET NULL` | Posting-process copy used by the notesheet and order |
| `PostingReceive` | Same three fields | Copy of the approved sending remark used by joining |
| `PreviousRABServiceInfo` | Widen `Remarks` to `NVARCHAR(2000)`; add `SourcePostingReceiveId INT NULL` | Preserve both remarks and identify the joining that created the history record |
| `AdditionalRemarksInfo` | `SourcePostingReceiveId INT NULL` | Identify automatically generated confidential entries |

Add FKs for the two destination source IDs to `PostingReceive.Id`, without cascade delete, and unique filtered indexes on each nonnull source ID. Existing manual records keep NULL source IDs. Remember that the history key is `(EmployeeID, PreviousRABServiceID)`; the new source ID is an additional unique key, not a replacement.

`SendingRemarkCapturedAt` distinguishes a deliberately empty saved remark from a legacy row with no saved copy. Do not use `COALESCE(savedText, employeeText)` as the permanent reader: it would resurrect stale text after a user intentionally clears a value.

### Copy points

1. Sending: save normalized text and type together on the employee.
2. Adding to a NewPosting draft: capture both employee values on that member's `DraftPostingDetail`. Cover every active creation path, including `CreateDraftNewPostingHandler`, `AddDraftPostingDetailHandler`, and the NewPosting branch of `AddPostingOrderEmployeeHandler` when it creates a draft detail.
3. Editing an eligible draft: update the saved pair atomically; use the same submission/approval locks as the document. Keep `DraftPostingDetail.Remarks` separate.
4. Notesheet final approval: copy the approved draft values to `PostingReceive`, including the capture timestamp.
5. Order-creation fallback: when a receive row is missing, initialize it from the same source draft. Do not overwrite an existing approved copy just because an order was split/merged or regenerated.
6. Returned/reapproved notesheet: refresh copies only while still eligible for correction and not joined; invalidate/reset downstream approval through the existing workflow before accepting changed approved content. Block edits if an approved downstream order remains effective.
7. Joining: read only the approved saved receive values. Do not read mutable `EmployeeInfo.SendingRemark` as a fallback for newly captured processes.

The source for a merged order member is `PostingOrderDetail.NoteSheetId ?? PostingOrderMaster.NoteSheetId`. Resolve that source notesheet's draft and member; never apply the primary notesheet's remark to every member. Draft IDs are shared numerically across NewPosting and InterPosting tables, so always resolve the notesheet type first.

## 5. Backend work

### Sending and correction APIs

- Extend `SetIsSendingNotesheetStatus` command, controller request DTO, and handler with nullable `SendingRemarkType`.
- Validate allowed values and 500-character text limit server-side. Trim text, normalize empty to NULL, and reject a nonnull type with blank text. The UI must send explicit NULL when resetting to `-`.
- Save text/type together and reject unauthorized or locked-flow updates server-side. An omitted type from an older client means None on a new send; old callers must not accidentally preserve a previous process's type.
- Add both fields to employee-list projections (`EmployeeList`, `vw_EmployeeList`, and any explicit supernumerary query mappings).
- Extend the authorized draft update contract with the saved sending text/type, distinct from ordinary `Remarks`. Enforce document editability in the handler, not only in Angular.
- Preserve the new workflow field in `UpdateEmployeeInfoHandler`, which already preserves stored workflow fields during general profile updates.
- Wherever removal/decline resets `SendingRemark`, clear its type at the same time. Audit `RemoveDraftPostingDetailsHandler` and `DeclineNoteSheetInfoHandler`. At successful NewPosting joining clear the employee's current sending pair after preserving the process copy, preventing reuse on a later send. Do not clear it during unrelated InterPosting operations.

Example single-send payload:

```json
{
  "employeeId": 123,
  "isSendingNotesheetStatus": "draft",
  "sendingRemark": "Posting requested near the home district.",
  "sendingRemarkType": "RequestPosting"
}
```

Use the existing status enum's actual value; the new type is independent of status. Clearing the dropdown sends `"sendingRemarkType": null` with the text retained.

### Queries, notesheet, and order readers

- Extend `VwDraftPostingWithEmployees`, relevant DTOs in `rab.Model/ViewModels/PostingViewModels.cs`, and Angular posting models with the type.
- Update `sp_GetDraftPostingEmployees.sql` and `vw_DraftPostingWithEmployees.sql` to return the captured draft text/type for a captured row.
- Update both `vw_PostingOrderWithEmployees.sql` and `vw_NewPostingOrderWithEmployees.sql` to read the member's source NewPosting draft copy. Preserve the existing InterPosting remark source.
- Keep standalone SQL, EF result shapes, and deployment copies consistent. In particular, the supplied `Deploy_PostingOrderSplitMerge.sql` embeds several affected views: ensure running an older deployment script cannot silently restore live employee remark reads after the new migration.
- For legacy display only, use a deliberate uncaptured-row rule during migration; do not let a null text on a captured row trigger a live employee lookup.

### Receive/join transaction

Implement destination routing in `ReceivePostingMembersHandler`, which is shared by the joining screens:

1. Validate request duplicates, dates, IDs, and access before changing tracked entities. Resolve each pending receive row's exact notesheet and active order detail.
2. Require an approved, nondeleted notesheet and an approved, nondeleted posting order. Reject a removed member, cancelled joining, cancelled order, missing linkage, or ambiguous active linkage. Unknown notesheet types must fail validation rather than default to NewPosting.
3. Load the approved sending copy for NewPosting. Legacy type NULL and InterPosting take the existing joining-only history path.
4. Create the new history row with `SourcePostingReceiveId` and the composition rule above. For ConfidentialRemark, also create `AdditionalRemarksInfo` with `EmployeeID`, `AdditionalRemarks`, `IsConfidential = true`, source ID, and standard audit fields from the validated receive actor/time.
5. Mark the receive/order detail received, update current service and present-status records, and reset appropriate employee fields within the same transaction as both destination writes.
6. Claim/recheck pending rows under a consistent database lock or equivalent conditional transition so concurrent joins cannot both run. Retain the filtered unique source indexes as a final duplicate-write guard. Serialize per employee where needed for the existing `MAX(PreviousRABServiceID) + 1` allocation and active-service updates.
7. Roll back the batch on any invalid pending item or failed write. A repeated already-received item is a no-op only when its completed outputs are consistent; mixed retry batches process remaining valid pending items once. Return clear per-ID outcomes/counts. Do not report success for IDs that were ignored or never existed.

The UI sends receive IDs, joining date, and joining remarks as today. It must not supply the authoritative sending text/type during joining. The same backend rules must apply to other callers of the shared receive endpoint.

## 6. Frontend work

### New joinee sending screen

Files: `new-joinee-sending-notesheet.ts/.html/.scss`, `models/employee-list.model.ts`, `models/enums.ts`, and `services/employee-list.service.ts` under `ROFIMS-Frontend/src/app`.

- Add the shared type definition/options and a PrimeNG select beside each Remark input: `-`, Request Posting, Confidential Remark. Use an explicit NULL option and clear support.
- Default legacy/missing values to `-`; keep the selection after a reload when saved.
- Apply existing permission and in-process disabling rules to both controls. Disable them while their send is in progress to keep the submitted pair consistent.
- Include text/type in single send and every per-member call in the existing multi-select send. Validate selected rows first and identify rows with a type but no text.
- Changing a type or clearing it must preserve the text. Existing per-member partial-failure feedback for multi-select send must preserve failed-row edits/selections.
- Audit the shared service caller `supernumerary-list.ts`: an omitted type must have defined None behavior; no hidden inherited classification.

### Draft, notesheet, and order screens

- Extend Angular posting models and API mappings with the saved type.
- Show the saved type beside the sending remark in `add-draft-new-posting`, `notesheet-list`, and `notesheet-preview/posting` where relevant. Provide correction in the editable draft view using the backend correction rules.
- Keep document text built from the saved sending text plus ordinary draft remarks. Do not print the enum value into the remark text.
- Check `posting-order-generate` and `posting-order-preview` mappings/rendering so both regular and split/merge generation use the correct member's saved remark. No extra dropdown is needed on these approved-document screens.

### Joining screen

- Keep the existing joining Remark input, with a label/help text explaining it is separate from the earlier sending remark.
- No destination selector is needed here; routing follows the approved saved choice. The backend performs the destination writes.
- Verify success/retry feedback reflects the new backend outcomes. Avoid adding confidential text to the general pending list or receive response merely to explain routing.

## 7. Migration and rollout

1. Add a dedicated, rerunnable migration such as `rab.Api/Migrations/Deploy_NewJoineeRemarkRouting.sql`, with matching standalone SQL changes. Add columns/indexes only when missing and do not reset classifications on rerun.
2. Add nullable fields first; keep existing types NULL. Widen history `Remarks` and align its model/view limits.
3. Capture a best-effort legacy display copy for existing draft/receive rows from their source data, recording capture time. The existing system has no reliable historical sending snapshot, so the migration cannot reconstruct what an old approved document originally displayed. Do not invent classifications or automatically route legacy text.
4. Leave already joined history and confidential records unchanged. No retrospective inserts or type inference.
5. Deploy backend/query updates and frontend together in a controlled release; test against a database copy before production. Verify older SQL deployment scripts cannot overwrite the updated views.
6. If rollback is needed, disable new UI/routing while retaining additive data and the wider history column. Do not drop the saved values or generated confidential entries.

## 8. Acceptance and verification

| Scenario | Expected result |
|---|---|
| Request Posting → send → notesheet approve → order approve → join | Original sending text reaches the new history `Remarks`; no confidential row |
| Confidential Remark through the same flow | One confidential additional-remarks row; sending text absent from general history |
| Either option changed back to `-` | Text retained in the notesheet; no automatic destination copy |
| Option changed from Request to Confidential before submission | Only the corrected choice routes at joining |
| Correction after submission/approval | Locked unless the authorized return/reapproval process makes the document editable |
| Nonblank type with blank text / invalid enum / oversized text | Clear validation error; no partial send/join |
| Mixed members and types in a multi-select send/join | Each member uses their own saved pair |
| Notesheet/order generated or approved, but member has not joined | No destination entries yet |
| Order not approved, cancelled, member removed, or joining cancelled | Direct receive API call rejected; no destination entries |
| Split notesheet or merged order | Correct source notesheet/member remark for each joined employee |
| Employee remark changes after an approved process | Approved saved remark and eventual destination stay unchanged |
| Same member enters a later process | Earlier document/remark remains unchanged; no stale classification reuse |
| Repeated/concurrent receive requests | One history row and at most one confidential row per receive ID |
| Failure while inserting confidential/history data | Entire joining transaction rolls back |
| Joining remark present with Request Posting | Both values preserved by the documented composition rule |
| Confidential type plus ordinary joining remark | Only ordinary joining text in history; confidential sending text only in confidential destination |
| Bangla, 500-character sending text, and 500-character joining text | Round trip without lost characters/truncation |
| Legacy NULL types and InterPosting joining | Existing joining-remark behavior preserved; no inferred routing |
| Migration run twice; general employee profile saved | No duplicate schema/data changes; workflow metadata retained |

Implement focused backend integration tests for transaction rollback, approval gates, routing, source-notesheet resolution, and concurrency/retries. Verify dropdown reset and per-row single/multi-send payloads in the frontend, then manually exercise the full approval/joining path and both destination profile views. Build the API and frontend after implementation. This planning-only change does not require application test execution.

## 9. Suggested implementation order

1. Migration, models, constraints, and source-ID indexes.
2. Sending API validation and capture/correction lifecycle.
3. Query/view/DTO updates and approved receive copies on both creation paths.
4. Transactional join routing and duplicate protection.
5. Sending dropdown, draft correction, and dependent frontend mappings.
6. Integration checks, end-to-end acceptance, and deployment documentation.
