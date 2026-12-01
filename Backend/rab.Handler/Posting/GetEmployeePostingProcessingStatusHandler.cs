using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.Posting;
using ViewModels;

namespace Handler.Posting;

public class GetEmployeePostingProcessingStatusHandler : IRequestHandler<GetEmployeePostingProcessingStatusRequest, EmployeePostingProcessingStatusDto>
{
    private readonly IDraftPostingService _service;

    public GetEmployeePostingProcessingStatusHandler(IDraftPostingService service)
    {
        _service = service;
    }

    public async Task<EmployeePostingProcessingStatusDto> Handle(GetEmployeePostingProcessingStatusRequest request, CancellationToken cancellationToken)
    {
        return await _service.GetEmployeePostingProcessingStatusAsync(request.EmployeeId, cancellationToken);
    }
}
