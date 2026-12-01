using Interfaces;
using MediatR;
using Queries.BankAccInfo;
using rab.Models;

namespace Handler.BankAccInfo;

public class GetBankAccInfoByEmployeeViewHandler : IRequestHandler<GetBankAccInfoByEmployeeView, List<BankAccInfoByEmployeeView>>
{
    private readonly IBankAccInfoByEmployeeViewQuery _query;

    public GetBankAccInfoByEmployeeViewHandler(IBankAccInfoByEmployeeViewQuery query) => _query = query;

    public async Task<List<BankAccInfoByEmployeeView>> Handle(GetBankAccInfoByEmployeeView request, CancellationToken cancellationToken)
        => await _query.GetByEmployeeIdAsync(request.EmployeeId, cancellationToken);
}
