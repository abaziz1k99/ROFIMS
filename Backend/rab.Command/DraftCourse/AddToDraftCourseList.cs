using MediatR;
using ViewModels;

namespace Commands.DraftCourse;

public record AddToDraftCourseListRequest(
    string CourseNo,
    int? CourseNameId,
    List<DraftCourseMemberRequest> Members,
    string CreatedBy,
    string DateFrom = null,
    string DateTo = null
) : IRequest<ResultViewModel>;

public class DraftCourseMemberRequest
{
    public int EmployeeId { get; set; }
    public string ServiceId { get; set; }
    public string RabId { get; set; }
    public string FullNameEN { get; set; }
    public string RankName { get; set; }
    public string CorpsName { get; set; }
    public string TradeName { get; set; }
    public string MotherUnitName { get; set; }
}
