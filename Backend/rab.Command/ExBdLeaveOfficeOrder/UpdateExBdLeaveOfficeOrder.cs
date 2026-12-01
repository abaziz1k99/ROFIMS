using MediatR;
using ViewModels;

namespace Commands.ExBdLeaveOfficeOrder;

public record UpdateExBdLeaveOfficeOrderRequest(
    int Id,
    string LetterNo,
    string LetterDate,
    string Subject,
    string AddressTo,
    string ReferenceNo,
    string Body,
    string Onulipi,
    string Attachments,
    string TextType,
    string FilesReferences,
    string Status,
    string Remarks,
    string UpdatedBy,
    int? ApprovalEmployeeId = null
) : IRequest<ResultViewModel>;
