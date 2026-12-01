using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.ExBdLeaveClearance;
using Interfaces;
using MediatR;
using ViewModels;

namespace Handler.ExBdLeaveClearance;

public class UpdateExBdLeaveClearanceHandler : IRequestHandler<UpdateExBdLeaveClearanceRequest, ResultViewModel>
{
    private readonly IExBdLeaveClearanceService _service;

    public UpdateExBdLeaveClearanceHandler(IExBdLeaveClearanceService service)
    {
        _service = service;
    }

    public async Task<ResultViewModel> Handle(UpdateExBdLeaveClearanceRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return await _service.UpdateClearanceAsync(
                request.Id,
                request.LetterNo,
                request.LetterDate,
                request.Subject,
                request.AddressTo,
                request.ReferenceNo,
                request.Body,
                request.Onulipi,
                request.Attachments,
                request.TextType,
                request.FilesReferences,
                request.Status,
                request.Remarks,
                request.UpdatedBy,
                cancellationToken,
                request.ApprovalEmployeeId);
        }
        catch (Exception ex)
        {
            return new ResultViewModel { StatusCode = 500, Description = ex.Message };
        }
    }
}
