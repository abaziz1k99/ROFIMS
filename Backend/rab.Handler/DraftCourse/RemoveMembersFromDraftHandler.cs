using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.DraftCourse;
using Interfaces;
using MediatR;
using ViewModels;

namespace Handler.DraftCourse;

public class RemoveMembersFromDraftHandler : IRequestHandler<RemoveMembersFromDraftRequest, ResultViewModel>
{
    private readonly IDraftCourseService _service;

    public RemoveMembersFromDraftHandler(IDraftCourseService service) => _service = service;

    public async Task<ResultViewModel> Handle(RemoveMembersFromDraftRequest request, CancellationToken cancellationToken)
    {
        try
        {
            if (request?.EmployeeIds == null || request.EmployeeIds.Count == 0)
                return new ResultViewModel { StatusCode = 400, Description = "At least one employee ID required." };
            await _service.RemoveMembersFromDraftAsync(request.DraftListId, request.EmployeeIds, cancellationToken);
            return new ResultViewModel { StatusCode = 200, Description = "OK" };
        }
        catch (Exception ex)
        {
            return new ResultViewModel { StatusCode = 500, Description = ex.Message };
        }
    }
}
