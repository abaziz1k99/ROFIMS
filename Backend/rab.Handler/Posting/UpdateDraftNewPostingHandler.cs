using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.Posting;
using MediatR;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Handler.Posting;

public class UpdateDraftNewPostingHandler : IRequestHandler<UpdateDraftNewPostingRequest, ResultViewModel>
{
    private readonly Entity _db;

    public UpdateDraftNewPostingHandler(Entity db)
    {
        _db = db;
    }

    public async Task<ResultViewModel> Handle(UpdateDraftNewPostingRequest request, CancellationToken cancellationToken)
    {
        var master = await _db.DraftPostingMaster.FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);
        if (master == null)
            return new ResultViewModel { StatusCode = 404, Description = "Draft not found." };

        if (!string.IsNullOrWhiteSpace(request.DraftPostingNo))
            master.DraftPostingNo = request.DraftPostingNo.Trim();

        if (!string.IsNullOrWhiteSpace(request.DraftPostingDate) && DateOnly.TryParse(request.DraftPostingDate, out var d))
            master.DraftPostingDate = d;

        if (request.DraftPostingStatus != null)
            master.DraftPostingStatus = request.DraftPostingStatus;

        // null = leave unchanged; "" = clear; any value = set (comma-separated CommonCode ids).
        if (request.EmployeeTypeIds != null)
            master.EmployeeTypeIds = string.IsNullOrWhiteSpace(request.EmployeeTypeIds) ? null : request.EmployeeTypeIds.Trim();

        master.LastUpdatedBy = "system";
        master.Lastupdate = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);
        return new ResultViewModel { StatusCode = 200, Description = "Draft updated successfully." };
    }
}
