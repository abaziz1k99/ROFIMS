using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.Posting;
using Interfaces;
using MediatR;
using ViewModels;

namespace Handler.Posting;

public class UpdatePostingOrderHandler : IRequestHandler<UpdatePostingOrderRequest, ResultViewModel>
{
    private readonly IPostingOrderService _service;

    public UpdatePostingOrderHandler(IPostingOrderService service)
    {
        _service = service;
    }

    public async Task<ResultViewModel> Handle(UpdatePostingOrderRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return await _service.UpdatePostingOrderAsync(
                request.Id,
                request.PostingOrderNo,
                request.PostingOrderDate,
                request.PostingType,
                request.RefPostingOrderMasterId,
                request.ReferenceNumber,
                request.Subject,
                request.MainText,
                request.SubText,
                request.TextType,
                request.FilesReferences,
                request.Status,
                request.Remarks,
                request.FooterText,
                request.EmployeeIds,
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
