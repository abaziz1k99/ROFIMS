using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Queries.Posting;

/// <summary>
/// Full note-sheet processing list for a single employee (all 4 note-sheet types
/// with their downstream document status). Backed by
/// dbo.usp_GetEmployeeNoteSheetProcessingList.
/// </summary>
public record GetEmployeeNoteSheetProcessingListRequest(
    int EmployeeId
) : IRequest<List<EmployeeNoteSheetProcessingDto>>;
