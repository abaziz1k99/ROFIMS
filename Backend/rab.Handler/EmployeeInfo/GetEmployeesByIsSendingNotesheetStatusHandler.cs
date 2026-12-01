using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using rab.Models;

namespace Handler.EmployeeInfo;

public class GetEmployeesByIsSendingNotesheetStatusHandler
    : IRequestHandler<GetEmployeesByIsSendingNotesheetStatusRequest, List<EmployeeList>>
{
    private readonly ISupernumeraryListQuery _query;

    public GetEmployeesByIsSendingNotesheetStatusHandler(ISupernumeraryListQuery query)
    {
        _query = query;
    }

    public async Task<List<EmployeeList>> Handle(
        GetEmployeesByIsSendingNotesheetStatusRequest request,
        CancellationToken cancellationToken)
    {
        return await _query.GetByIsSendingNotesheetStatusAsync(request.Status ?? string.Empty, cancellationToken);
    }
}
