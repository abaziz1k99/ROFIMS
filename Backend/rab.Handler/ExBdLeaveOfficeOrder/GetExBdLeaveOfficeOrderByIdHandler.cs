using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.ExBdLeaveOfficeOrder;
using ViewModels;

namespace Handler.ExBdLeaveOfficeOrder;

public class GetExBdLeaveOfficeOrderByIdHandler : IRequestHandler<GetExBdLeaveOfficeOrderByIdRequest, ExBdLeaveOfficeOrderWithDetailsDto>
{
    private readonly IExBdLeaveOfficeOrderService _service;

    public GetExBdLeaveOfficeOrderByIdHandler(IExBdLeaveOfficeOrderService service)
    {
        _service = service;
    }

    public async Task<ExBdLeaveOfficeOrderWithDetailsDto> Handle(GetExBdLeaveOfficeOrderByIdRequest request, CancellationToken cancellationToken)
    {
        return await _service.GetOfficeOrderByIdAsync(request.Id, cancellationToken);
    }
}
