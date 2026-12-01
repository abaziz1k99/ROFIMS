using MediatR;
using ViewModels;

namespace Commands.Posting;

public record UpdatePostingOrderRequest(
    int Id,
    string PostingOrderNo,
    string PostingOrderDate,
    string PostingType,
    int? RefPostingOrderMasterId,
    string ReferenceNumber,
    string Subject,
    string MainText,
    string SubText,
    string TextType,
    string FilesReferences,
    string Status,
    string Remarks,
    string FooterText,
    List<int> EmployeeIds,
    string UpdatedBy,
    int? ApprovalEmployeeId = null
) : IRequest<ResultViewModel>;
