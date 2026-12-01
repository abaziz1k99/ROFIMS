using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.OfficeOrder;
using ViewModels;

namespace Handler.OfficeOrder;

public class GetOfficeOrderByIdHandler : IRequestHandler<GetOfficeOrderByIdRequest, GeneralNotesheetOfficeOrderWithDetailsDto>
{
    private readonly IOfficeOrderService _service;

    public GetOfficeOrderByIdHandler(IOfficeOrderService service)
    {
        _service = service;
    }

    public async Task<GeneralNotesheetOfficeOrderWithDetailsDto> Handle(GetOfficeOrderByIdRequest request, CancellationToken cancellationToken)
    {
        return await _service.GetOfficeOrderByIdAsync(request.Id, cancellationToken);
    }
}
