using MediatR;
using ViewModels;

namespace Commands.ExBdLeaveOfficeOrder;

public record CreateExBdLeaveOfficeOrderRequest(
    string LetterNo,
    string LetterDate,
    int NoteSheetId,
    string Subject,
    string AddressTo,
    string ReferenceNo,
    string Body,
    string Onulipi,
    string Attachments,
    string TextType,
    string FilesReferences,
    string Remarks,
    string CreatedBy,
    int? PostingOrderNumberConfigId = null,
    int? ApprovalEmployeeId = null
) : IRequest<ResultViewModel>;
