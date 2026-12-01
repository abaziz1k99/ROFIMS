using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Commands.OfficeOrder;

/// <summary>
/// NoteSheetSubjectId … Members only apply to an office order without a note sheet;
/// Members NULL leaves the member rows untouched.
/// </summary>
public record UpdateOfficeOrderRequest(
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
    int? ApprovalEmployeeId = null,
    // ── Office order without a note sheet ──
    int? NoteSheetSubjectId = null,
    string EmployeeTypeIds = null,
    bool? ShowMembersTable = null,
    string OrderFormat = null,
    int? UnitId = null,
    int? WingBattalionId = null,
    int? BranchId = null,
    int? SubBranchId = null,
    int? SectionId = null,
    int? SubSectionId = null,
    List<OfficeOrderMemberInput> Members = null
) : IRequest<ResultViewModel>;
