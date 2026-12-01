using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.DraftCourse;
using ViewModels;

namespace Handler.DraftCourse;

public class GetDraftCourseListsHandler : IRequestHandler<GetDraftCourseListsRequest, List<DraftCourseListDto>>
{
    private readonly IDraftCourseService _service;

    public GetDraftCourseListsHandler(IDraftCourseService service)
    {
        _service = service;
    }

    public async Task<List<DraftCourseListDto>> Handle(GetDraftCourseListsRequest request, CancellationToken cancellationToken)
    {
        return await _service.GetDraftCourseListsAsync(cancellationToken);
    }
}
