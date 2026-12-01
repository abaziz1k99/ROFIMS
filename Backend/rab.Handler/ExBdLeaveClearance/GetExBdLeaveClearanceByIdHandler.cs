using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.ExBdLeaveClearance;
using ViewModels;

namespace Handler.ExBdLeaveClearance;

public class GetExBdLeaveClearanceByIdHandler : IRequestHandler<GetExBdLeaveClearanceByIdRequest, ExBdLeaveClearanceWithDetailsDto>
{
    private readonly IExBdLeaveClearanceService _service;

    public GetExBdLeaveClearanceByIdHandler(IExBdLeaveClearanceService service)
    {
        _service = service;
    }

    public async Task<ExBdLeaveClearanceWithDetailsDto> Handle(GetExBdLeaveClearanceByIdRequest request, CancellationToken cancellationToken)
    {
        return await _service.GetClearanceByIdAsync(request.Id, cancellationToken);
    }
}
