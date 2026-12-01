using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.OfficeOrder;
using Interfaces;
using MediatR;
using ViewModels;

namespace Handler.OfficeOrder;

public class CreateOfficeOrderHandler : IRequestHandler<CreateOfficeOrderRequest, ResultViewModel>
{
    private readonly IOfficeOrderService _service;

    public CreateOfficeOrderHandler(IOfficeOrderService service)
    {
        _service = service;
    }

    public async Task<ResultViewModel> Handle(CreateOfficeOrderRequest request, CancellationToken cancellationToken)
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
                request.ApprovalEmployeeId,
                new OfficeOrderOwnFields
                {
                    NoteSheetSubjectId = request.NoteSheetSubjectId,
                    EmployeeTypeIds = request.EmployeeTypeIds,
                    ShowMembersTable = request.ShowMembersTable,
                    OrderFormat = request.OrderFormat,
                    UnitId = request.UnitId,
                    WingBattalionId = request.WingBattalionId,
                    BranchId = request.BranchId,
                    SubBranchId = request.SubBranchId,
                    SectionId = request.SectionId,
                    SubSectionId = request.SubSectionId,
                    Members = request.Members
                });
        }
        catch (Exception ex)
        {
            return new ResultViewModel { StatusCode = 500, Description = ex.Message };
        }
    }
}
