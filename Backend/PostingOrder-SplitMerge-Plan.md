# Plan: Split / Merge Posting Orders (Notesheet ↔ Office Order, many-to-many)

## Goal

Add a new menu where office (posting) orders can be generated so that:

- **Split:** members of one notesheet are divided across several office orders.
- **Merge:** members of several notesheets are combined into one office order.

**Rules**

- A notesheet member can be in only **one** office order.
- Members not yet put in an order (**remaining** members) must still show on the original pages:
  - `/posting/posting-order-generate`
  - `/posting/inter-posting-order-generate`
- A notesheet with **no** remaining members must not appear in any notesheet dropdown.

---

## How it works today

- Both routes use the component [posting-order-generate.ts](../ROFIMS-Frontend/src/app/Components/Features/posting-order-generate/posting-order-generate.ts), and route `data.postingType` switches between them. You pick **one** notesheet, it loads that notesheet's draft members, and you generate **one** order.
- `PostingOrderMaster.NoteSheetId` is a single column, so the relationship is fixed at 1 notesheet → 1 order.
- [GetApprovedNoteSheetsForPostingOrderHandler.cs](rab.Handler/Posting/GetApprovedNoteSheetsForPostingOrderHandler.cs) hides a notesheet as soon as **any** order exists for it. Members removed on the page before generating are lost, because the notesheet disappears from the dropdown.
- About 15 places join `PostingOrderMaster.NoteSheetId` to find a member's draft row, transfer unit and `PostingReceive`:
  - Views: `vw_PostingOrderWithEmployees`, `vw_NewPostingOrderWithEmployees`, `vw_PendingPostingJoining`, `vw_EmployeePostingProcessingStatus`
  - Stored procedure: `usp_GetEmployeeNoteSheetProcessingList`
  - Handlers: `RemovePostingOrderEmployee`, `AddPostingOrderEmployee`, `CancelPostingJoining`, `ReceivePostingMembers`, `GetPendingPostingJoining`, `GetApprovedPostingOrders`, `GetNoteSheetInfoByStatus`
  - Service: `PostingOrderService.UpdatePostingOrderAsync` / `GetPostingOrderMastersAsync`

---

## Core design

**Track the source notesheet on each member, not on the order.**

| Change | Purpose |
|---|---|
| `PostingOrderDetail.NoteSheetId INT NULL` (FK → `NoteSheetInfo`), backfilled from `master.NoteSheetId` | Records which notesheet each member came from, so one order can hold members from many notesheets |
| Keep `PostingOrderMaster.NoteSheetId` as the **primary** notesheet (the first one selected) | Existing screens and reports keep working without a big-bang rewrite |
| Unique filtered index `UX_PostingOrderDetail_NoteSheet_Employee (NoteSheetId, EmployeeId) WHERE NoteSheetId IS NOT NULL` | Enforces in the database that a notesheet member can't be in two orders |
| `NoteSheetInfo.IsPostingOrderClosed BIT NOT NULL DEFAULT 0`, set to `1` for every notesheet that already has an order at deploy time | Stops old notesheets from suddenly reappearing because of members removed before generating under the old rules |

### Definition: remaining member

A member in the notesheet's draft (`DraftPostingDetail` / `DraftInterPostingDetail` for `NoteSheetInfo.DraftPostingMasterId`) that has **no** `PostingOrderDetail` row for (that `NoteSheetId`, `EmployeeId`) under a non-deleted `PostingOrderMaster`.

### Definition: notesheet available in a dropdown

The notesheet must meet all of these:

- `FinalApprovalStatus = approve`
- of the page's posting type
- `IsPostingOrderClosed = 0`
- **at least one remaining member**

---

## Backend (rofims)

> Schema changes go in one idempotent `Deploy_PostingOrderSplitMerge.sql`, run manually. No EF migration.

### 1. SQL script — `Deploy_PostingOrderSplitMerge.sql`
- Add `PostingOrderDetail.NoteSheetId` and backfill it from `PostingOrderMaster.NoteSheetId`.
- Create the unique filtered index `UX_PostingOrderDetail_NoteSheet_Employee`.
- Add `NoteSheetInfo.IsPostingOrderClosed` and backfill `1` for notesheets that already have an order.
- `ALTER VIEW` for `vw_PostingOrderWithEmployees`, `vw_NewPostingOrderWithEmployees`, `vw_PendingPostingJoining` and `vw_EmployeePostingProcessingStatus`, and alter `usp_GetEmployeeNoteSheetProcessingList`. Each joins the draft, `PostingReceive` and `NoteSheetInfo` on `COALESCE(pd.NoteSheetId, pm.NoteSheetId)`.
- Insert the new menu rows and permission keys, following `Menu_PostingOrderGenerate.sql` and `populate-permission-keys.sql`.

### 2. Models
- `PostingOrderDetail.NoteSheetId` (`int?`, FK)
- `NoteSheetInfo.IsPostingOrderClosed` (`bool`)

### 3. `GetApprovedNoteSheetsForPostingOrderHandler`
- Replace the "has any order" exclusion with the remaining-member rule.
- Add `TotalMembers` and `RemainingMembers` to `ApprovedNoteSheetForPostingOrderDto`.

### 4. New query — `GetRemainingNoteSheetMembers(noteSheetIds[], postingType)`
- Returns the same row shape as `GetDraftPostingEmployees` / `GetDraftInterPostingEmployees`, plus `NoteSheetId` and `NoteSheetNo`.
- Returns **remaining members only**.
- Both the original pages and the new pages use it.

### 5. `PostingOrderService.CreatePostingOrderAsync`
- Accept `Members: [{ noteSheetId, employeeId }]`. The old `NoteSheetId + EmployeeIds` input still works and is mapped onto `Members`.
- Validate:
  - every notesheet is approved, of the same posting type, and not closed;
  - each member belongs to that notesheet's draft;
  - no member is already used — checked inside a transaction with `UPDLOCK`, with the unique index as a backstop.
- Create `PostingReceive` rows **per notesheet**, using that notesheet's `DraftPostingMasterId`.
- Set `master.NoteSheetId` to the first notesheet. Set `detail.NoteSheetId` on every member row.
- Take the number prefix's language (BN/EN) from the request's `TextType`, not from a single notesheet.

### 6. Per-member handlers — resolve the source notesheet per row
Use `detail.NoteSheetId ?? master.NoteSheetId` in:
- `UpdatePostingOrderAsync`. It hard-deletes and re-adds detail rows, so it **must carry each row's `NoteSheetId` over**.
- `RemovePostingOrderEmployeeHandler`
- `AddPostingOrderEmployeeHandler`
- `CancelPostingJoiningHandler`
- `ReceivePostingMembersHandler`
- `GetPendingPostingJoiningHandler`
- `GetApprovedPostingOrdersHandler`

### 7. Lists
- `GetPostingOrderMastersAsync` returns all source notesheet numbers joined with commas, plus the union of `EmployeeTypeIds`, for the member-type access filter.
- `GetNoteSheetInfoByStatusHandler.HasPostingOrder` checks the `PostingOrderDetail.NoteSheetId` rows.

---

## Frontend (ROFIMS-Frontend)

### 1. New menu, same component
Rather than copying the 777-line component, add a `multi: true` mode to `PostingOrderGenerateComponent`:

```ts
{ path: 'posting/posting-order-split-merge',       loadComponent: ..., data: { postingType: 'NewPosting',   multi: true } },
{ path: 'posting/inter-posting-order-split-merge', loadComponent: ..., data: { postingType: 'InterPosting', multi: true } },
```

### 2. Multi mode UI
- A **multi-select** of notesheets, showing only those with remaining members and labelled e.g. `NS-123 (5/12 remaining)`.
- The members table groups rows by source notesheet with checkboxes, including select-all per notesheet and a **Source Notesheet** column.
- সূত্র (references) are auto-filled with one entry per selected notesheet (number and approval date).
- The rest of the form is unchanged: order-number config, date, approver, text and অনুলিপি.
- **Generate** sends only the checked members. Unchecked members stay remaining, and the notesheet list is refreshed after each save.
- **Split** = select one notesheet and generate several orders, each with a subset.
- **Merge** = select several notesheets and generate one order.

### 3. Original pages (single mode)
- Load **remaining members only** through the new endpoint.
- Use the same dropdown filter. A notesheet with no remaining members is hidden.
- Removing a member on the page no longer loses them; they stay remaining. Add a hint saying so.

### 4. Other changes
- `posting.service.ts`: `getRemainingNoteSheetMembers(...)`, and a `members[]` payload for `createPostingOrder`.
- `posting.model.ts`: `TotalMembers`, `RemainingMembers`, `NoteSheetId` / `NoteSheetNo` on member rows.
- `app.routes.ts`: the two new routes.
- Posting order list and preview: show multiple notesheet numbers.

---

## Rollout order

1. Run the SQL script (on a test DB first).
2. Backend: models → queries → create → per-member handlers → lists.
3. Frontend single mode (the regression check on the existing two pages).
4. Frontend multi mode (the new menu).
5. Menu and permissions.

## Test cases

- [ ] Split one notesheet into 3 orders. Each member ends up in exactly one order.
- [ ] Merge 3 notesheets into 1 order. The preview shows all 3 notesheet numbers as সূত্র.
- [ ] Generate leftover members from the original page.
- [ ] A notesheet with no remaining members disappears from all dropdowns.
- [ ] Two users generating from the same notesheet at once: the second gets a clean error, not a duplicate.
- [ ] Pending joining, receive and cancel-joining work on a merged order (correct transfer unit per member).
- [ ] Old notesheets (`IsPostingOrderClosed = 1`) do not reappear.
- [ ] The member-type access filter still works on lists.

---

## Open decisions (defaults in brackets)

1. **Members removed from an unapproved order:** should they go back into "remaining"?
   [No. Today they're reset to Supernumerary / Serving and are out of the flow.]
2. **Members of a fully cancelled order:** should they go back into "remaining"?
   [No. This matches today's rule that a cancelled order still uses up the notesheet.]
3. **Bangla and English notesheets in one order:** allow or block?
   [Block. One order has one `TextType`.]
4. **Old notesheets that already have an order:** freeze them with `IsPostingOrderClosed`, or let their leftover members be generated?
   [Freeze.]
