using MediatR;
using ViewModels;

namespace Queries.EmployeeInfo;

public record GetRabUnitReportRequest(GenericReportRequest Request)
    : IRequest<ScopedReportResult<GenericReportRow>>
{
    public string? CurrentUserId { get; init; }
}
