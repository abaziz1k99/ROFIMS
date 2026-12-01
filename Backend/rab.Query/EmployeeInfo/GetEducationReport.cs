using MediatR;
using ViewModels;

namespace Queries.EmployeeInfo;

public record GetEducationReportRequest(EducationReportRequest Request)
    : IRequest<ScopedReportResult<EducationReportRow>>
{
    public string? CurrentUserId { get; init; }
}
