using ViewModels;
using MediatR;
using System.Collections.Generic;

namespace Commands.NoteSheetReferenceEmployee
{
    /// <summary>
    /// Replaces all reference employees for a given NoteSheetId with the supplied list.
    /// Removes old rows, inserts/updates rows with InformationJson.
    /// </summary>
    public record SyncNoteSheetReferenceEmployees(
        int NoteSheetId,
        List<ReferenceEmployeeItem> Employees,
        string UpdatedBy
    ) : IRequest<ResultViewModel>;

    public class ReferenceEmployeeItem
    {
        public int EmployeeId { get; set; }
        public int? PostedOutId { get; set; }
        public string InformationJson { get; set; }
    }
}
