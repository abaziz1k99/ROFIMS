using MediatR;
using ViewModels;

namespace Queries.EmployeeInfo;

public record GetSpecialQualificationReportRequest(GenericReportRequest Request)
    : IRequest<ScopedReportResult<GenericReportRow>>
{
    public string? CurrentUserId { get; init; }
}
