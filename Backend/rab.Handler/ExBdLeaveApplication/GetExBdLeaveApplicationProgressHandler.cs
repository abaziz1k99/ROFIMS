using Interfaces;
using MediatR;
using Queries.ExBdLeaveApplication;
using rab.Models;

namespace Handler.ExBdLeaveApplication;

public class GetExBdLeaveApplicationProgressHandler : IRequestHandler<GetExBdLeaveApplicationProgress, List<ExBdLeaveApplicationProgress>>
{
    private readonly IExBdLeaveApplicationProgressQuery _query;

    public GetExBdLeaveApplicationProgressHandler(IExBdLeaveApplicationProgressQuery query)
    {
        _query = query;
    }

    public async Task<List<ExBdLeaveApplicationProgress>> Handle(GetExBdLeaveApplicationProgress request, CancellationToken cancellationToken)
    {
        return await _query.GetByEmployeeAsync(request.EmployeeId, cancellationToken);
    }
}
