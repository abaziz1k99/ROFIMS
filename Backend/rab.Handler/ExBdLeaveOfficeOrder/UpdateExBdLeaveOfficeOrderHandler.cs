using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.ExBdLeaveOfficeOrder;
using Interfaces;
using MediatR;
using ViewModels;

namespace Handler.ExBdLeaveOfficeOrder;

public class UpdateExBdLeaveOfficeOrderHandler : IRequestHandler<UpdateExBdLeaveOfficeOrderRequest, ResultViewModel>
{
    private readonly IExBdLeaveOfficeOrderService _service;

    public UpdateExBdLeaveOfficeOrderHandler(IExBdLeaveOfficeOrderService service)
    {
        _service = service;
    }

    public async Task<ResultViewModel> Handle(UpdateExBdLeaveOfficeOrderRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return await _service.UpdateOfficeOrderAsync(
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
