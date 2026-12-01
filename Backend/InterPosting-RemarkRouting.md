# Inter-posting remark routing

Extends the new-joinee behavior to `/serving-members-for-inter-posting`.

- `-` keeps the sending text but disables automatic copying at joining.
- `Request Posting` copies the approved inter-posting remark to the new RAB history record. A separate joining remark is retained as well.
- `Confidential Remark` creates an `AdditionalRemarksInfo` entry with `IsConfidential = true` at joining. The confidential text is excluded from general history remarks.

Each member has their own selection. The sending screen retains edits across pagination and failed sends. Authorized remark corrections can be saved after submission or downstream approval, and update the matching pending joining copy in the same transaction. Completed joining history and confidential entries are retained.

In notesheet preview edit mode, both posting types have one existing remarks input with a remark-type dropdown. Changing its text or type updates the routing copy from that same input. Unchanged rows retain their saved sending copy. Identical notesheet and routing text is displayed once in notesheet/order previews.

The employee's current `InterPostingRemark`/`InterPostingRemarkType` is copied to `DraftInterPostingDetail`. Approval copies those values to the shared `PostingReceive.SendingRemark`/`SendingRemarkType` fields for that source notesheet. Joining uses this approved copy, rather than mutable employee fields. Split/merged orders retain each member's source. Existing source-ID constraints and the joining transaction protect destination writes against duplicates.

## Deployment

Run one of these in SSMS, on the intended ROFIMS database, then restart the rebuilt API and deploy the frontend:

- Full installation or rerun: [Deploy_NewJoineeRemarkRouting_All.sql](Deploy_NewJoineeRemarkRouting_All.sql), including both new and inter posting.
- When new-joinee remark routing is already installed: [Deploy_InterPostingRemarkRouting.sql](rab.Api/Migrations/Deploy_InterPostingRemarkRouting.sql).

Legacy types remain unclassified. The migrations capture existing display values once, preserve saved copies on rerun, and do not create retrospective history/confidential entries. Test on a database copy first.

## Verification

- Backend policy checks: `dotnet run --project tools/RemarkRoutingChecks`.
- Frontend checks: `ng test --watch=false --browsers=ChromeHeadless --ts-config=tsconfig.remark-routing.spec.json --include=src/app/Components/Features/presently-serving-members/presently-serving-members.spec.ts`. The dedicated TypeScript configuration isolates this suite from unrelated existing specs.
- Build the API and Angular app.
- After database deployment, verify both classified choices and None through notesheet approval, order approval, and joining. Also verify split/merged orders, retrying a join, and returned-document corrections against a test database.
