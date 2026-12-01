using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.NoteSheetReferenceEmployee;
using rab.Model.Enums;
using rab.Models;

namespace Handler.NoteSheetReferenceEmployee
{
    public class GetPostedOutClearanceInfoHandler
        : IRequestHandler<GetPostedOutClearanceInfo, PostedOutClearanceInfoDto>
    {
        private readonly Entity _db;
        public GetPostedOutClearanceInfoHandler(Entity db)
        {
            _db = db;
        }

        public async Task<PostedOutClearanceInfoDto> Handle(GetPostedOutClearanceInfo request, CancellationToken cancellationToken)
        {
            var dto = new PostedOutClearanceInfoDto { EmployeeId = request.EmployeeId };

            // Latest Permanent Posting (MO Change) / posted-out record for this employee.
            var posted = await _db.PermanentPostingMORecord
                .Where(r => r.PostedOutEmployeeId == request.EmployeeId)
                .OrderByDescending(r => r.Id)
                .Select(r => new { r.Id, r.PostingUnitId, r.RelieverEmployeeId })
                .FirstOrDefaultAsync(cancellationToken);

            var postedOutId = posted != null ? (int?)posted.Id : null;
            dto.PostedOutId = postedOutId;
            dto.HasPostedOut = postedOutId.HasValue;

            if (postedOutId.HasValue)
            {
                // Resolve the Posting Unit (mother-org transfer destination) name for the members table.
                if (posted.PostingUnitId.HasValue)
                {
                    var unit = await _db.MotherOrg
                        .Where(m => m.OrgId == posted.PostingUnitId.Value)
                        .Select(m => new { m.OrgNameEN, m.OrgNameBN })
                        .FirstOrDefaultAsync(cancellationToken);
                    if (unit != null)
                    {
                        dto.PostingUnitId = posted.PostingUnitId;
                        dto.PostingUnitName = unit.OrgNameEN;
                        dto.PostingUnitNameBN = unit.OrgNameBN;
                    }
                }

                await FillRelieverAsync(dto, request.EmployeeId, posted.RelieverEmployeeId, cancellationToken);

                // Is this posted-out member already referenced in ANOTHER note-sheet that is still
                // live? Cancelled clearance note-sheets are ignored — once a note-sheet is cancelled
                // the member is free again and may be added to a new one. Approved/pending note-sheets
                // still block (an approved clearance is a hard block). Latest live one wins.
                var used = await (
                    from re in _db.NoteSheetReferenceEmployee
                    join n in _db.NoteSheetInfo on re.NoteSheetId equals n.NoteSheetId
                    where re.PostedOutId == postedOutId
                        && (!request.ExcludeNoteSheetId.HasValue || re.NoteSheetId != request.ExcludeNoteSheetId.Value)
                        && n.CurrentStatus != NoteSheetCurrentStatus.Cancel
                    orderby re.Id descending
                    select new { n.NoteSheetId, n.NoteSheetNo, n.FinalApprovalStatus })
                    .FirstOrDefaultAsync(cancellationToken);

                if (used != null)
                {
                    dto.UsedInNoteSheetId = used.NoteSheetId;
                    dto.UsedInNoteSheetNo = used.NoteSheetNo;
                    dto.UsedInNoteSheetApproved = used.FinalApprovalStatus == ApprovalStatus.Approve;
                }
                else
                {
                    // No live note-sheet blocks the member. But if an earlier clearance note-sheet was
                    // cancelled, surface it so the UI can warn while still allowing the re-add.
                    var cancelledNo = await (
                        from re in _db.NoteSheetReferenceEmployee
                        join n in _db.NoteSheetInfo on re.NoteSheetId equals n.NoteSheetId
                        where re.PostedOutId == postedOutId
                            && (!request.ExcludeNoteSheetId.HasValue || re.NoteSheetId != request.ExcludeNoteSheetId.Value)
                            && n.CurrentStatus == NoteSheetCurrentStatus.Cancel
                        orderby re.Id descending
                        select n.NoteSheetNo)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (cancelledNo != null)
                    {
                        dto.HasCancelledNoteSheet = true;
                        dto.CancelledNoteSheetNo = cancelledNo;
                    }
                }
            }

            return dto;
        }

        /// <summary>
        /// Reliever columns for the members table. Mirrors vw_ReportLongStayNominalRoll:
        /// latest joinee detail across ALL of the member's posting records, reliever EmployeeID
        /// resolved by cascade (record FK → joinee FK → ServiceId+Prefix+MotherOrg match), and the
        /// joined EmployeeInfo row preferred over the typed-in joinee values.
        /// </summary>
        private async Task FillRelieverAsync(PostedOutClearanceInfoDto dto, int postedOutEmployeeId, int? recordRelieverEmployeeId, CancellationToken ct)
        {
            var joinee = await (
                from r in _db.PermanentPostingMORecord
                join j in _db.PermanentPostingJoineeDetail on (int?)r.Id equals j.PermanentPostingMORecordId
                where r.PostedOutEmployeeId == postedOutEmployeeId
                orderby j.Id descending
                select new { j.EmployeeId, j.ServiceId, j.PrefixId, j.MotherOrgId, j.NameBangla, j.Rank, j.Corps, j.Trade })
                .FirstOrDefaultAsync(ct);

            var relieverEmployeeId = recordRelieverEmployeeId ?? joinee?.EmployeeId;
            if (relieverEmployeeId == null && joinee != null && !string.IsNullOrEmpty(joinee.ServiceId))
            {
                // ServiceId alone is not unique across EmployeeInfo — match the full triple.
                relieverEmployeeId = await _db.VwEmployeeServiceOverview
                    .Where(v => v.ServiceId == joinee.ServiceId
                        && v.PrefixId == joinee.PrefixId
                        && v.MotherOrganizationId == joinee.MotherOrgId)
                    .OrderBy(v => v.EmployeeID)
                    .Select(v => (int?)v.EmployeeID)
                    .FirstOrDefaultAsync(ct);
            }

            var emp = relieverEmployeeId == null ? null : await _db.EmployeeInfo
                .Where(e => e.EmployeeID == relieverEmployeeId.Value)
                .Select(e => new { e.FullNameEN, e.FullNameBN, e.Rank, e.Branch, e.Trade, e.JoiningDate })
                .FirstOrDefaultAsync(ct);

            if (emp == null && joinee == null) return;

            // The joinee row only carries a Bangla name, so it is the fallback for both languages.
            dto.RelieverName = emp?.FullNameEN ?? joinee?.NameBangla;
            dto.RelieverNameBN = emp?.FullNameBN ?? joinee?.NameBangla;
            dto.RelieverJoiningDate = emp?.JoiningDate;

            var rankId = emp?.Rank ?? joinee?.Rank;
            var corpsId = emp?.Branch ?? joinee?.Corps;
            var tradeId = emp?.Trade ?? joinee?.Trade;
            var ids = new[] { rankId, corpsId, tradeId }.Where(i => i.HasValue).Select(i => i.Value).ToList();
            if (ids.Count == 0) return;

            var codes = await _db.CommonCode
                .Where(c => ids.Contains(c.CodeId) && (c.CodeType == "MotherOrgRank" || c.CodeType == "Corps" || c.CodeType == "Trade"))
                .Select(c => new { c.CodeId, c.CodeType, c.CodeValueEN, c.CodeValueBN })
                .ToListAsync(ct);

            var rank = codes.FirstOrDefault(c => c.CodeId == rankId && c.CodeType == "MotherOrgRank");
            var corps = codes.FirstOrDefault(c => c.CodeId == corpsId && c.CodeType == "Corps");
            var trade = codes.FirstOrDefault(c => c.CodeId == tradeId && c.CodeType == "Trade");
            dto.RelieverRank = rank?.CodeValueEN;
            dto.RelieverRankBN = rank?.CodeValueBN;
            dto.RelieverCorps = corps?.CodeValueEN;
            dto.RelieverCorpsBN = corps?.CodeValueBN;
            dto.RelieverTrade = trade?.CodeValueEN;
            dto.RelieverTradeBN = trade?.CodeValueBN;
        }
    }
}
