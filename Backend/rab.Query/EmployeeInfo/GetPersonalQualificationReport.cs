using MediatR;
using ViewModels;

namespace Queries.EmployeeInfo;

public record GetPersonalQualificationReportRequest(GenericReportRequest Request)
    : IRequest<ScopedReportResult<GenericReportRow>>
{
    public string? CurrentUserId { get; init; }
}
