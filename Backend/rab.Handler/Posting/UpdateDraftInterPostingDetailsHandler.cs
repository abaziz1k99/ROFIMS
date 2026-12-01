using System;
using System.Data;
using Microsoft.AspNetCore.Http;
using rab.Model.Enums;
using Queries.EmployeeInfo;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Commands.Posting;
using MediatR;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Handler.Posting;

public class UpdateDraftInterPostingDetailsHandler : IRequestHandler<UpdateDraftInterPostingDetailsRequest, ResultViewModel>
{
    private readonly Entity _db;

    private readonly IHttpContextAccessor _http;
    private readonly IMediator _mediator;
    public UpdateDraftInterPostingDetailsHandler(Entity db, IHttpContextAccessor http, IMediator mediator)
        => (_db, _http, _mediator) = (db, http, mediator);

    public async Task<ResultViewModel> Handle(UpdateDraftInterPostingDetailsRequest request, CancellationToken cancellationToken)
    {
        if (request.Items == null || request.Items.Count == 0)
            return new ResultViewModel { StatusCode = 400, Description = "No items to update." };

        if (request.Items.Any(i => i == null) || request.Items.Select(i => i.Id).Distinct().Count() != request.Items.Count)
            return new ResultViewModel { StatusCode = 400, Description = "Invalid or duplicate detail items." };
        return await _db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            _db.ChangeTracker.Clear();
            await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            var result = await UpdateLockedAsync(request, cancellationToken);
            if (result.StatusCode == 200) await tx.CommitAsync(cancellationToken);
            else _db.ChangeTracker.Clear();
            return result;
        });
    }

    private async Task<ResultViewModel> UpdateLockedAsync(UpdateDraftInterPostingDetailsRequest request, CancellationToken cancellationToken)
    {
        var ids = request.Items.Select(i => i.Id).Distinct().ToList();
        var details = await _db.DraftInterPostingDetail
            .Where(d => ids.Contains(d.Id))
            .ToListAsync(cancellationToken);

        if (details.Count != ids.Count)
            return new ResultViewModel { StatusCode = 404, Description = "No matching detail records found." };

        var itemMap = request.Items.ToDictionary(i => i.Id);
        foreach (var detail in details.Where(d => itemMap[d.Id].UpdateInterPostingRemark))
        {
            var item = itemMap[detail.Id];
            var error = SendingRemarkType.Validate(SendingRemarkType.Normalize(item.InterPostingRemark),
                SendingRemarkType.Normalize(item.InterPostingRemarkType));
            if (error != null) return new ResultViewModel { StatusCode = 400, Description = error };
            if (!await PostingWorkflowAccess.CanUpdateAsync(_db, _http, new[] {
                "posting/add-draft-inter-posting", "notesheet-list/draft-inter-posting",
                "notesheet-list/pending-inter-posting", "notesheet-list/all-inter-posting" }, cancellationToken))
                return new ResultViewModel { StatusCode = 403, Description = "You do not have permission to correct sending remarks." };
            var access = await _mediator.Send(new CheckMemberAccess(detail.EmployeeId)
                { CurrentUserId = PostingWorkflowAccess.UserId(_http) }, cancellationToken);
            if (!access.Accessible) return new ResultViewModel { StatusCode = 403, Description = access.Reason };
        }

        foreach (var detail in details)
        {
            if (itemMap.TryGetValue(detail.Id, out var item))
            {
                detail.TransferRabUnitId = item.TransferRabUnitId;
                detail.Remarks = item.Remarks;
                if (item.UpdateInterPostingRemark)
                {
                    detail.InterPostingRemark = SendingRemarkType.Normalize(item.InterPostingRemark);
                    detail.InterPostingRemarkType = SendingRemarkType.Normalize(item.InterPostingRemarkType);
                    detail.InterPostingRemarkCapturedAt = DateTimeOffset.UtcNow;

                    // Keep the joining copy current when a remark is corrected after approval.
                    var sheetIds = _db.NoteSheetInfo
                        .Where(n => !n.IsDeleted && n.NoteSheetType == NoteSheetType.InterPosting
                            && n.DraftPostingMasterId == detail.DraftInterPostingMasterId)
                        .Select(n => n.NoteSheetId);
                    var pendingReceives = await _db.PostingReceive
                        .Where(r => r.EmployeeId == detail.EmployeeId
                            && r.DraftPostingMasterId == detail.DraftInterPostingMasterId
                            && r.DraftPostingDetailId == detail.Id
                            && sheetIds.Contains(r.NoteSheetId ?? 0)
                            && r.ReceiveStatus == PostingReceiveStatus.Pending)
                        .ToListAsync(cancellationToken);
                    foreach (var receive in pendingReceives)
                    {
                        receive.SendingRemark = detail.InterPostingRemark;
                        receive.SendingRemarkType = detail.InterPostingRemarkType;
                        receive.SendingRemarkCapturedAt = detail.InterPostingRemarkCapturedAt;
                        receive.Lastupdate = detail.InterPostingRemarkCapturedAt;
                    }
                }
            }
        }

        await _db.SaveChangesAsync(cancellationToken);
        return new ResultViewModel { StatusCode = 200, Description = "Details updated successfully." };
    }
}
