using Interfaces;
using MediatR;
using Queries.AddressInfo;
using rab.Models;

namespace Handler.AddressInfo;

public class GetAddressInfoByEmployeeViewHandler : IRequestHandler<GetAddressInfoByEmployeeView, List<AddressInfoByEmployeeView>>
{
    private readonly IAddressInfoByEmployeeViewQuery _query;

    public GetAddressInfoByEmployeeViewHandler(IAddressInfoByEmployeeViewQuery query) => _query = query;

    public async Task<List<AddressInfoByEmployeeView>> Handle(GetAddressInfoByEmployeeView request, CancellationToken cancellationToken)
        => await _query.GetByEmployeeIdAsync(request.EmployeeId, cancellationToken);
}
