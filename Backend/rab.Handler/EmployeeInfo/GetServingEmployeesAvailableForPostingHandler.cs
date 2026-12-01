using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using rab.Models;

namespace Handler.EmployeeInfo;

public class GetServingEmployeesAvailableForPostingHandler
    : IRequestHandler<GetServingEmployeesAvailableForPostingRequest, List<EmployeeList>>
{
    private readonly ISupernumeraryListQuery _query;

    public GetServingEmployeesAvailableForPostingHandler(ISupernumeraryListQuery query)
    {
        _query = query;
    }

    public async Task<List<EmployeeList>> Handle(
        GetServingEmployeesAvailableForPostingRequest request,
        CancellationToken cancellationToken)
    {
        return await _query.GetServingEmployeesAvailableForPostingAsync(cancellationToken);
    }
}
