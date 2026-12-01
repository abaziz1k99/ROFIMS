using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.ExBdLeaveOfficeOrder;
using Interfaces;
using MediatR;
using ViewModels;

namespace Handler.ExBdLeaveOfficeOrder;

public class CreateExBdLeaveOfficeOrderHandler : IRequestHandler<CreateExBdLeaveOfficeOrderRequest, ResultViewModel>
{
    private readonly IExBdLeaveOfficeOrderService _service;

    public CreateExBdLeaveOfficeOrderHandler(IExBdLeaveOfficeOrderService service)
    {
        _service = service;
    }

    public async Task<ResultViewModel> Handle(CreateExBdLeaveOfficeOrderRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return await _service.CreateOfficeOrderAsync(
                request.LetterNo,
                request.LetterDate,
                request.NoteSheetId,
                request.Subject,
                request.AddressTo,
                request.ReferenceNo,
                request.Body,
                request.Onulipi,
                request.Attachments,
                request.TextType,
                request.FilesReferences,
                request.Remarks,
                request.CreatedBy,
                cancellationToken,
                request.PostingOrderNumberConfigId,
                request.ApprovalEmployeeId);
        }
        catch (Exception ex)
        {
            return new ResultViewModel { StatusCode = 500, Description = ex.Message };
        }
    }
}
