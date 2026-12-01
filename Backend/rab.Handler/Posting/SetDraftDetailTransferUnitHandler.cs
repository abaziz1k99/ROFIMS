using System.Threading;
using System.Threading.Tasks;
using Commands.Posting;
using MediatR;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Handler.Posting;

public class SetDraftDetailTransferUnitHandler : IRequestHandler<SetDraftDetailTransferUnitRequest, ResultViewModel>
{
    private readonly Entity _db;

    public SetDraftDetailTransferUnitHandler(Entity db) => _db = db;

    public async Task<ResultViewModel> Handle(SetDraftDetailTransferUnitRequest request, CancellationToken cancellationToken)
    {
        if (request.IsInterPosting)
        {
            var detail = await _db.DraftInterPostingDetail
                .FirstOrDefaultAsync(d => d.DraftInterPostingMasterId == request.DraftPostingMasterId
                                       && d.EmployeeId == request.EmployeeId, cancellationToken);
            if (detail == null)
                return new ResultViewModel { StatusCode = 404, Description = "Inter posting detail not found for this employee." };

            detail.TransferRabUnitId = request.TransferRabUnitId;
        }
        else
        {
            var detail = await _db.DraftPostingDetail
                .FirstOrDefaultAsync(d => d.DraftPostingMasterId == request.DraftPostingMasterId
                                       && d.EmployeeId == request.EmployeeId, cancellationToken);
            if (detail == null)
                return new ResultViewModel { StatusCode = 404, Description = "Draft posting detail not found for this employee." };

            detail.TransferRabUnitId = request.TransferRabUnitId;
        }

        await _db.SaveChangesAsync(cancellationToken);
        return new ResultViewModel { StatusCode = 200, Description = "Transfer unit updated." };
    }
}
