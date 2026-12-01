using System.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Commands.PostingReceive;
using rab.Models;
using rab.Model.Enums;
using ViewModels;

namespace Handler.PostingReceive;

public class CreatePostingReceiveRecordsHandler : IRequestHandler<CreatePostingReceiveRecordsRequest, ResultViewModel>
{
    private readonly Entity _db;
    public CreatePostingReceiveRecordsHandler(Entity db) => _db = db;

    public async Task<ResultViewModel> Handle(CreatePostingReceiveRecordsRequest request, CancellationToken ct)
    {
        return await _db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            _db.ChangeTracker.Clear();
            await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            // Same lock as order generation: missing-record creation cannot race with it.
            await _db.Database.ExecuteSqlInterpolatedAsync(
                $"SELECT NoteSheetId FROM dbo.NoteSheetInfo WITH (UPDLOCK, ROWLOCK) WHERE NoteSheetId = {request.NoteSheetId}", ct);
            var sheet = await _db.NoteSheetInfo.AsNoTracking().SingleOrDefaultAsync(n => n.NoteSheetId == request.NoteSheetId, ct);
            if (sheet == null || sheet.IsDeleted || sheet.FinalApprovalStatus != ApprovalStatus.Approve
                || sheet.DraftPostingMasterId != request.DraftPostingMasterId
                || (sheet.NoteSheetType != NoteSheetType.NewPosting && sheet.NoteSheetType != NoteSheetType.InterPosting))
                return new ResultViewModel { StatusCode = 409, Description = "An approved posting notesheet is required." };

            var isNew = sheet.NoteSheetType == NoteSheetType.NewPosting;
            var details = isNew
                ? await _db.DraftPostingDetail.AsNoTracking().Where(d => d.DraftPostingMasterId == request.DraftPostingMasterId)
                    .Select(d => new ReceiveSource(d.Id, d.EmployeeId, d.TransferRabUnitId, d.SendingRemark, d.SendingRemarkType, d.SendingRemarkCapturedAt)).ToListAsync(ct)
                : await _db.DraftInterPostingDetail.AsNoTracking().Where(d => d.DraftInterPostingMasterId == request.DraftPostingMasterId)
                    .Select(d => new ReceiveSource(d.Id, d.EmployeeId, d.TransferRabUnitId, d.InterPostingRemark, d.InterPostingRemarkType, d.InterPostingRemarkCapturedAt)).ToListAsync(ct);
            var existing = await _db.PostingReceive.Where(r => r.NoteSheetId == request.NoteSheetId
                && r.DraftPostingMasterId == request.DraftPostingMasterId).ToListAsync(ct);
            var approvedOrderExists = await (from d in _db.PostingOrderDetail
                join m in _db.PostingOrderMaster on d.PostingOrderMasterId equals m.Id
                where (d.NoteSheetId ?? m.NoteSheetId) == request.NoteSheetId && !m.IsDeleted && m.ApprovalStatus == ApprovalStatus.Approve
                select d.Id).AnyAsync(ct);
            var now = DateTimeOffset.UtcNow;
            var count = 0;
            foreach (var detail in details)
            {
                var records = existing.Where(r => r.EmployeeId == detail.EmployeeId).ToList();
                if (records.Count > 1)
                    throw new InvalidOperationException("Duplicate receive rows exist for a notesheet member.");
                var record = records.SingleOrDefault();
                if (record == null)
                {
                    record = new rab.Models.PostingReceive {
                        DraftPostingMasterId = request.DraftPostingMasterId,
                        DraftPostingDetailId = detail.Id, NoteSheetId = request.NoteSheetId,
                        EmployeeId = detail.EmployeeId, TransferRabUnitId = detail.UnitId,
                        ReceiveStatus = PostingReceiveStatus.Pending,
                        CreatedBy = request.CreatedBy ?? "system", CreatedDate = now
                    };
                    _db.PostingReceive.Add(record);
                    count++;
                }
                // A returned/reapproved sheet refreshes only pending, unapproved-downstream copies.
                else if (record.ReceiveStatus != PostingReceiveStatus.Pending || approvedOrderExists) continue;
                // PostingReceive holds the approved source pair for either posting type.
                record.SendingRemark = detail.Remark;
                record.SendingRemarkType = detail.Type;
                record.SendingRemarkCapturedAt = detail.CapturedAt;
            }
            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return new ResultViewModel { StatusCode = 200, Description = $"{count} receive record(s) created; pending remark copies synchronized." };
        });
    }

    private sealed record ReceiveSource(int Id, int EmployeeId, int? UnitId, string Remark, string Type, DateTimeOffset? CapturedAt);
}
