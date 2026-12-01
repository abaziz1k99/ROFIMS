using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using ViewModels;

namespace Handler.EmployeeInfo;

public class GetServingMemberFilterOptionsHandler : IRequestHandler<GetServingMemberFilterOptions, ServingMemberFilterOptions>
{
    private readonly IServingMemberFilterOptionsQuery _query;

    public GetServingMemberFilterOptionsHandler(IServingMemberFilterOptionsQuery query)
    {
        _query = query;
    }

    public async Task<ServingMemberFilterOptions> Handle(GetServingMemberFilterOptions request, CancellationToken cancellationToken)
    {
        return await _query.GetFilterOptionsAsync(cancellationToken);
    }
}
