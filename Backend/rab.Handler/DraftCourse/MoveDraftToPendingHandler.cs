using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.DraftCourse;
using Interfaces;
using MediatR;
using ViewModels;

namespace Handler.DraftCourse;

public class MoveDraftToPendingHandler : IRequestHandler<MoveDraftToPendingRequest, ResultViewModel>
{
    private readonly IDraftCourseService _service;

    public MoveDraftToPendingHandler(IDraftCourseService service) => _service = service;

    public async Task<ResultViewModel> Handle(MoveDraftToPendingRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await _service.MoveDraftToPendingAsync(request.DraftListId, request.UpdatedBy ?? "User", cancellationToken);
            return new ResultViewModel { StatusCode = 200, Description = "Draft sent for final approval." };
        }
        catch (Exception ex)
        {
            return new ResultViewModel { StatusCode = 500, Description = ex.Message };
        }
    }
}
