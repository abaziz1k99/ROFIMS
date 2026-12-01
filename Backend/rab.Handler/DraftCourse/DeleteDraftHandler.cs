using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.DraftCourse;
using Interfaces;
using MediatR;
using ViewModels;

namespace Handler.DraftCourse;

public class DeleteDraftHandler : IRequestHandler<DeleteDraftRequest, ResultViewModel>
{
    private readonly IDraftCourseService _service;

    public DeleteDraftHandler(IDraftCourseService service) => _service = service;

    public async Task<ResultViewModel> Handle(DeleteDraftRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await _service.DeleteDraftAsync(request.DraftListId, cancellationToken);
            return new ResultViewModel { StatusCode = 200, Description = "Draft deleted successfully." };
        }
        catch (Exception ex)
        {
            return new ResultViewModel { StatusCode = 500, Description = ex.Message };
        }
    }
}
