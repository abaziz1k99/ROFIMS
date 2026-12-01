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

public class SetBulkIsSendingNotesheetStatusHandler : IRequestHandler<SetBulkIsSendingNotesheetStatus, ResultViewModel>
{
    private readonly Entity _db;
    private readonly IHttpContextAccessor _http;
    private readonly IMediator _mediator;

    public SetBulkIsSendingNotesheetStatusHandler(Entity db, IHttpContextAccessor http, IMediator mediator)
        => (_db, _http, _mediator) = (db, http, mediator);

    public async Task<ResultViewModel> Handle(SetBulkIsSendingNotesheetStatus request, CancellationToken ct)
    {
        if (request.Employees == null || request.Employees.Count == 0
            || request.Employees.Any(e => e == null || e.EmployeeId <= 0)
            || request.Employees.Select(e => e.EmployeeId).Distinct().Count() != request.Employees.Count)
            return new ResultViewModel { StatusCode = 400, Description = "Provide valid, distinct employee IDs." };
        if (request.IsSendingNotesheetStatus != "draftInterPosting")
            return new ResultViewModel { StatusCode = 400, Description = "Use the inter-posting workflow to change member status." };
        if (!await PostingWorkflowAccess.CanUpdateAsync(_db, _http,
            new[] { "serving-members-for-inter-posting", "presently-serving-members" }, ct))
            return new ResultViewModel { StatusCode = 403, Description = "You do not have permission to send inter-posting members." };
        foreach (var item in request.Employees)
        {
            var error = SendingRemarkType.Validate(SendingRemarkType.Normalize(item.InterPostingRemark),
                SendingRemarkType.Normalize(item.InterPostingRemarkType));
            if (error != null) return new ResultViewModel { StatusCode = 400, Description = $"Employee {item.EmployeeId}: {error}" };
            var access = await _mediator.Send(new CheckMemberAccess(item.EmployeeId)
                { CurrentUserId = PostingWorkflowAccess.UserId(_http) }, ct);
            if (!access.Accessible) return new ResultViewModel { StatusCode = 403, Description = access.Reason };
        }
        return await _db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            _db.ChangeTracker.Clear();
            await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            var ids = string.Join(",", request.Employees.Select(e => e.EmployeeId).OrderBy(i => i));
            var employees = await _db.EmployeeInfo.FromSqlInterpolated(
                $"SELECT * FROM dbo.EmployeeInfo WITH (UPDLOCK, ROWLOCK) WHERE EmployeeID IN (SELECT CONVERT(int, value) FROM STRING_SPLIT({ids}, ','))")
                .ToListAsync(ct);
            if (employees.Count != request.Employees.Count)
                return new ResultViewModel { StatusCode = 404, Description = "One or more employees were not found. No members were sent." };
            if (employees.Any(e => e.PostingStatus != PostingStatus.Servings || !string.IsNullOrEmpty(e.IsSendingNotesheetStatus)))
                return new ResultViewModel { StatusCode = 409, Description = "One or more members are no longer serving or are already in a posting process. Reload and select again." };
            var itemMap = request.Employees.ToDictionary(e => e.EmployeeId);
            var now = DateTimeOffset.UtcNow;
            var actor = PostingWorkflowAccess.Actor(_http, "system");
            foreach (var employee in employees)
            {
                var item = itemMap[employee.EmployeeID];
                employee.IsSendingNotesheetStatus = request.IsSendingNotesheetStatus;
                employee.InterPostingRemark = SendingRemarkType.Normalize(item.InterPostingRemark);
                employee.InterPostingRemarkType = SendingRemarkType.Normalize(item.InterPostingRemarkType);
                employee.LastUpdatedBy = actor;
                employee.Lastupdate = now;
            }
            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return new ResultViewModel { StatusCode = 200, Description = $"{employees.Count} employee(s) sent to inter posting." };
        });
    }
}
