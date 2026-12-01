using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.DraftCourse;
using ViewModels;

namespace Handler.DraftCourse;

public class GetRftsTrainingByCourseNoHandler : IRequestHandler<GetRftsTrainingByCourseNoRequest, List<RftsTrainingDto>>
{
    private readonly IDraftCourseService _service;

    public GetRftsTrainingByCourseNoHandler(IDraftCourseService service)
    {
        _service = service;
    }

    public async Task<List<RftsTrainingDto>> Handle(GetRftsTrainingByCourseNoRequest request, CancellationToken cancellationToken)
    {
        return await _service.GetRftsTrainingByCourseNoAsync(request.CourseNo, cancellationToken);
    }
}
