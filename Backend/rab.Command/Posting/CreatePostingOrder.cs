using MediatR;
using ViewModels;

namespace Commands.Posting;

public record CreatePostingOrderRequest(
    string PostingOrderNo,
    string PostingOrderDate,
    string PostingType,
    int NoteSheetId,
    int? RefPostingOrderMasterId,
    string ReferenceNumber,
    string Subject,
    string MainText,
    string SubText,
    string TextType,
    string FilesReferences,
    string Remarks,
    string FooterText,
    List<int> EmployeeIds,
    string CreatedBy,
    int? PostingOrderNumberConfigId = null,
    int? ApprovalEmployeeId = null,
    // Split / merge: members as (notesheet, employee) pairs, possibly from several notesheets.
    // When empty, NoteSheetId + EmployeeIds is used (single-notesheet order).
    List<PostingOrderMemberInput> Members = null
) : IRequest<ResultViewModel>;
