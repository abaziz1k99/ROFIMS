using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.DraftCourse;
using ViewModels;

namespace Handler.DraftCourse;

public class GetPendingApprovalListsHandler : IRequestHandler<GetPendingApprovalListsRequest, List<DraftCourseListDto>>
{
    private readonly IDraftCourseService _service;

    public GetPendingApprovalListsHandler(IDraftCourseService service)
    {
        _service = service;
    }

    public async Task<List<DraftCourseListDto>> Handle(GetPendingApprovalListsRequest request, CancellationToken cancellationToken)
    {
        return await _service.GetPendingApprovalListsAsync(cancellationToken);
    }
}
