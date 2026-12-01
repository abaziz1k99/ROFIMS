using MediatR;
using ViewModels;

namespace Queries.EmployeeInfo;

public record GetMotherOrgReportRequest(GenericReportRequest Request)
    : IRequest<ScopedReportResult<GenericReportRow>>
{
    public string? CurrentUserId { get; init; }
}
