using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.Posting;
using MediatR;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Handler.Posting;

public class UpdateDraftInterPostingHandler : IRequestHandler<UpdateDraftInterPostingRequest, ResultViewModel>
{
    private readonly Entity _db;

    public UpdateDraftInterPostingHandler(Entity db)
    {
        _db = db;
    }

    public async Task<ResultViewModel> Handle(UpdateDraftInterPostingRequest request, CancellationToken cancellationToken)
    {
        var master = await _db.DraftInterPostingMaster.FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);
        if (master == null)
            return new ResultViewModel { StatusCode = 404, Description = "Draft Inter Posting not found." };

        if (!string.IsNullOrWhiteSpace(request.DraftInterPostingNo))
            master.DraftInterPostingNo = request.DraftInterPostingNo.Trim();

        if (!string.IsNullOrWhiteSpace(request.DraftInterPostingDate) && DateOnly.TryParse(request.DraftInterPostingDate, out var d))
            master.DraftInterPostingDate = d;

        if (request.DraftInterPostingStatus != null)
            master.DraftInterPostingStatus = request.DraftInterPostingStatus;

        // null = leave unchanged; "" = clear; any value = set (comma-separated CommonCode ids).
        if (request.EmployeeTypeIds != null)
            master.EmployeeTypeIds = string.IsNullOrWhiteSpace(request.EmployeeTypeIds) ? null : request.EmployeeTypeIds.Trim();

        master.LastUpdatedBy = "system";
        master.Lastupdate = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);
        return new ResultViewModel { StatusCode = 200, Description = "Draft Inter Posting updated successfully." };
    }
}
