using System.Data;
using Commands.EmployeeInfo;
using Handler.Posting;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Queries.EmployeeInfo;
using rab.Model.Enums;
using rab.Models;
using ViewModels;

namespace Handler.EmployeeInfo;

public class SetIsSendingNotesheetStatusHandler : IRequestHandler<SetIsSendingNotesheetStatus, ResultViewModel>
{
    private readonly Entity _db;
    private readonly IHttpContextAccessor _http;
    private readonly IMediator _mediator;

    public SetIsSendingNotesheetStatusHandler(Entity db, IHttpContextAccessor http, IMediator mediator)
        => (_db, _http, _mediator) = (db, http, mediator);

    public async Task<ResultViewModel> Handle(SetIsSendingNotesheetStatus request, CancellationToken ct)
    {
        var text = SendingRemarkType.Normalize(request.SendingRemark);
        var type = SendingRemarkType.Normalize(request.SendingRemarkType);
        var error = SendingRemarkType.Validate(text, type);
        if (error != null) return new ResultViewModel { StatusCode = 400, Description = error };
        if (request.IsSendingNotesheetStatus != "draft")
            return new ResultViewModel { StatusCode = 400, Description = "Use the posting workflow to change an in-process member's status." };
        if (!await PostingWorkflowAccess.CanUpdateAsync(_db, _http,
            new[] { "new-joinee-sending-notesheet", "supernumerary-list" }, ct))
            return new ResultViewModel { StatusCode = 403, Description = "You do not have permission to send members." };
        var access = await _mediator.Send(new CheckMemberAccess(request.EmployeeId)
            { CurrentUserId = PostingWorkflowAccess.UserId(_http) }, ct);
        if (!access.Accessible) return new ResultViewModel { StatusCode = 403, Description = access.Reason };

        return await _db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            _db.ChangeTracker.Clear();
            await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            var emp = await _db.EmployeeInfo.FromSqlInterpolated(
                $"SELECT * FROM dbo.EmployeeInfo WITH (UPDLOCK, ROWLOCK) WHERE EmployeeID = {request.EmployeeId}")
                .SingleOrDefaultAsync(ct);
            if (emp == null) return new ResultViewModel { StatusCode = 404, Description = "Employee not found." };
            if (emp.PostingStatus != PostingStatus.Supernumerary
                || (!string.IsNullOrEmpty(emp.IsSendingNotesheetStatus) && emp.IsSendingNotesheetStatus != "draft"))
                return new ResultViewModel { StatusCode = 409, Description = "Member is already in a posting process." };
            emp.IsSendingNotesheetStatus = request.IsSendingNotesheetStatus;
            emp.SendingRemark = text;
            emp.SendingRemarkType = type;
            emp.LastUpdatedBy = PostingWorkflowAccess.Actor(_http, "system");
            emp.Lastupdate = DateTimeOffset.UtcNow;
            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return new ResultViewModel { StatusCode = 200, Description = "Member sent to the posting list." };
        });
    }
}
