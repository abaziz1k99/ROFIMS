using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Commands.EmployeeInfo;
using Interfaces;
using MediatR;
using ViewModels;

namespace Handler.EmployeeInfo;

public class AllocateRabIdHandler : IRequestHandler<AllocateRabIdCommand, List<AllocateRabIdResultItem>>
{
    private readonly IAllocateRabIdService _allocateRabIdService;

    public AllocateRabIdHandler(IAllocateRabIdService allocateRabIdService)
    {
        _allocateRabIdService = allocateRabIdService;
    }

    public async Task<List<AllocateRabIdResultItem>> Handle(
        AllocateRabIdCommand request,
        CancellationToken cancellationToken)
    {
        return await _allocateRabIdService.AllocateRabIdForEmployeesAsync(
            request.EmployeeIds ?? new List<int>(),
            cancellationToken);
    }
}
