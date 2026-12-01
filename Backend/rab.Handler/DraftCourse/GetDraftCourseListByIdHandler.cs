using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.DraftCourse;
using ViewModels;

namespace Handler.DraftCourse;

public class GetDraftCourseListByIdHandler : IRequestHandler<GetDraftCourseListByIdRequest, DraftCourseListDto>
{
    private readonly IDraftCourseService _service;

    public GetDraftCourseListByIdHandler(IDraftCourseService service)
    {
        _service = service;
    }

    public async Task<DraftCourseListDto> Handle(GetDraftCourseListByIdRequest request, CancellationToken cancellationToken)
    {
        return await _service.GetDraftCourseListByIdAsync(request.Id, cancellationToken);
    }
}
