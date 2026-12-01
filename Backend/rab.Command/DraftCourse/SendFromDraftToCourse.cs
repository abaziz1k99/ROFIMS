using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Commands.DraftCourse;

public record SendFromDraftToCourseRequest(
    int DraftListId,
    string CreatedBy,
    string CourseNo = null,
    int? CourseType = null,
    int? CourseName = null,
    int? TrainingInstituteId = null,
    string DateFrom = null,
    string DateTo = null,
    string Result = null,
    string Auth = null,
    string Remarks = null,
    List<MemberRemarkItem> MemberRemarks = null
) : IRequest<SendFromDraftToCourseResponse>;

public class MemberRemarkItem
{
    public int EmployeeId { get; set; }
    public string Remarks { get; set; }
}

public class SendFromDraftToCourseResponse
{
    public int StatusCode { get; set; }
    public string Description { get; set; }
    public int RecordsCreated { get; set; }
}
