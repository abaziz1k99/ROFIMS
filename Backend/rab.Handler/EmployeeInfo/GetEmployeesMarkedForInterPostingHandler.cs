using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using rab.Models;

namespace Handler.EmployeeInfo;

public class GetEmployeesMarkedForInterPostingHandler : IRequestHandler<GetEmployeesMarkedForInterPostingRequest, List<EmployeeList>>
{
    private readonly ISupernumeraryListQuery _query;

    public GetEmployeesMarkedForInterPostingHandler(ISupernumeraryListQuery query)
    {
        _query = query;
    }

    public async Task<List<EmployeeList>> Handle(GetEmployeesMarkedForInterPostingRequest request, CancellationToken cancellationToken)
    {
        return await _query.GetEmployeesMarkedForInterPostingAsync(cancellationToken);
    }
}
