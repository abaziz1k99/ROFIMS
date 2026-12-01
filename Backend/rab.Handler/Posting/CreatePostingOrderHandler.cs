using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.Posting;
using Interfaces;
using MediatR;
using ViewModels;

namespace Handler.Posting;

public class CreatePostingOrderHandler : IRequestHandler<CreatePostingOrderRequest, ResultViewModel>
{
    private readonly IPostingOrderService _service;

    public CreatePostingOrderHandler(IPostingOrderService service)
    {
        _service = service;
    }

    public async Task<ResultViewModel> Handle(CreatePostingOrderRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return await _service.CreatePostingOrderAsync(
                request.PostingOrderNo,
                request.PostingOrderDate,
                request.PostingType,
                request.NoteSheetId,
                request.RefPostingOrderMasterId,
                request.ReferenceNumber,
                request.Subject,
                request.MainText,
                request.SubText,
                request.TextType,
                request.FilesReferences,
                request.Remarks,
                request.FooterText,
                request.EmployeeIds,
                request.CreatedBy,
                cancellationToken,
                request.PostingOrderNumberConfigId,
                request.ApprovalEmployeeId,
                request.Members);
        }
        catch (Exception ex)
        {
            return new ResultViewModel { StatusCode = 500, Description = ex.Message };
        }
    }
}
