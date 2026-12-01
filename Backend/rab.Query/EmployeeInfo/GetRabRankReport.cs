using MediatR;
using ViewModels;

namespace Queries.EmployeeInfo;

public record GetRabRankReportRequest(GenericReportRequest Request)
    : IRequest<ScopedReportResult<GenericReportRow>>
{
    public string? CurrentUserId { get; init; }
}
