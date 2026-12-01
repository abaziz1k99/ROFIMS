using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.ExBdLeaveClearance;
using Interfaces;
using MediatR;
using ViewModels;

namespace Handler.ExBdLeaveClearance;

public class ApproveExBdLeaveClearanceHandler : IRequestHandler<ApproveExBdLeaveClearanceRequest, ResultViewModel>
{
    private readonly IExBdLeaveClearanceService _service;

    public ApproveExBdLeaveClearanceHandler(IExBdLeaveClearanceService service)
    {
        _service = service;
    }

    public async Task<ResultViewModel> Handle(ApproveExBdLeaveClearanceRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return await _service.ApproveClearanceAsync(
                request.Id,
                request.ApprovalNote,
                request.ApprovedBy,
                cancellationToken);
        }
        catch (Exception ex)
        {
            return new ResultViewModel { StatusCode = 500, Description = ex.Message };
        }
    }
}
