using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.DraftCourse;
using ViewModels;

namespace Handler.DraftCourse;

public class GetAllRftsTrainingHandler : IRequestHandler<GetAllRftsTrainingRequest, List<RftsTrainingDto>>
{
    private readonly IDraftCourseService _service;

    public GetAllRftsTrainingHandler(IDraftCourseService service)
    {
        _service = service;
    }

    public async Task<List<RftsTrainingDto>> Handle(GetAllRftsTrainingRequest request, CancellationToken cancellationToken)
    {
        return await _service.GetAllRftsTrainingAsync(cancellationToken);
    }
}
