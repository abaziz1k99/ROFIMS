using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using rab.Models;

namespace Handler.EmployeeInfo;

public class GetEmployeeSearchInfoHandler
    : IRequestHandler<GetEmployeeSearchInfo, EmployeeSearchInfo?>
{
    private readonly IEmployeeSearchInfoQuery _query;

    public GetEmployeeSearchInfoHandler(IEmployeeSearchInfoQuery query)
    {
        _query = query;
    }

    public async Task<EmployeeSearchInfo?> Handle(
        GetEmployeeSearchInfo request,
        CancellationToken cancellationToken)
    {
        return await _query.GetByEmployeeIdAsync(request.EmployeeID, cancellationToken);
    }
}
