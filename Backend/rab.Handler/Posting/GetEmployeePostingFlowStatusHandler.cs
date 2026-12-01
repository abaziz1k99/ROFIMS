using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.Posting;
using ViewModels;

namespace Handler.Posting;

public class GetEmployeePostingFlowStatusHandler : IRequestHandler<GetEmployeePostingFlowStatusRequest, List<EmployeePostingFlowStatusDto>>
{
    private readonly IDraftPostingService _service;

    public GetEmployeePostingFlowStatusHandler(IDraftPostingService service)
    {
        _service = service;
    }

    public async Task<List<EmployeePostingFlowStatusDto>> Handle(GetEmployeePostingFlowStatusRequest request, CancellationToken cancellationToken)
    {
        return await _service.GetEmployeePostingFlowStatusAsync(
            request.EmployeeIds ?? new List<int>(),
            request.PostingType ?? "New",
            cancellationToken);
    }
}
