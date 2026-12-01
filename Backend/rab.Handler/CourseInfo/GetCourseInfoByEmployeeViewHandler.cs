using Interfaces;
using MediatR;
using Queries.CourseInfo;
using rab.Models;

namespace Handler.CourseInfo;

public class GetCourseInfoByEmployeeViewHandler : IRequestHandler<GetCourseInfoByEmployeeView, List<CourseInfoByEmployeeView>>
{
    private readonly ICourseInfoByEmployeeViewQuery _query;

    public GetCourseInfoByEmployeeViewHandler(ICourseInfoByEmployeeViewQuery query) => _query = query;

    public async Task<List<CourseInfoByEmployeeView>> Handle(GetCourseInfoByEmployeeView request, CancellationToken cancellationToken)
        => await _query.GetByEmployeeIdAsync(request.EmployeeId, cancellationToken);
}
