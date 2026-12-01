using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Commands.OfficeOrder;

/// <summary>
/// NoteSheetId set → office order from an approved General note sheet.
/// NoteSheetId NULL → office order without a note sheet: NoteSheetSubjectId … Members carry
/// the note-sheet style inputs the order then holds itself.
/// </summary>
public record CreateOfficeOrderRequest(
    string LetterNo,
    string LetterDate,
    int? NoteSheetId,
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
