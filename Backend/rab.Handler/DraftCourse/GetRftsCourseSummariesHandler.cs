using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.DraftCourse;
using ViewModels;

namespace Handler.DraftCourse;

public class GetRftsCourseSummariesHandler : IRequestHandler<GetRftsCourseSummariesRequest, List<RftsCourseSummaryDto>>
{
    private readonly IDraftCourseService _service;

    public GetRftsCourseSummariesHandler(IDraftCourseService service)
    {
        _service = service;
    }

    public async Task<List<RftsCourseSummaryDto>> Handle(GetRftsCourseSummariesRequest request, CancellationToken cancellationToken)
    {
        return await _service.GetRftsCourseSummariesAsync(cancellationToken);
    }
}
