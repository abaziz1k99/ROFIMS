using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.DraftCourse;
using ViewModels;

namespace Handler.DraftCourse;

public class GetRftsTrainingByEmployeeIdHandler : IRequestHandler<GetRftsTrainingByEmployeeIdRequest, List<RftsTrainingDto>>
{
    private readonly IDraftCourseService _service;

    public GetRftsTrainingByEmployeeIdHandler(IDraftCourseService service)
    {
        _service = service;
    }

    public async Task<List<RftsTrainingDto>> Handle(GetRftsTrainingByEmployeeIdRequest request, CancellationToken cancellationToken)
    {
        return await _service.GetRftsTrainingByEmployeeIdAsync(request.EmployeeId, cancellationToken);
    }
}
