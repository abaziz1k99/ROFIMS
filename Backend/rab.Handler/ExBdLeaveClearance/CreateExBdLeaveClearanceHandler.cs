using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.ExBdLeaveClearance;
using Interfaces;
using MediatR;
using ViewModels;

namespace Handler.ExBdLeaveClearance;

public class CreateExBdLeaveClearanceHandler : IRequestHandler<CreateExBdLeaveClearanceRequest, ResultViewModel>
{
    private readonly IExBdLeaveClearanceService _service;

    public CreateExBdLeaveClearanceHandler(IExBdLeaveClearanceService service)
    {
        _service = service;
    }

    public async Task<ResultViewModel> Handle(CreateExBdLeaveClearanceRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return await _service.CreateClearanceAsync(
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
