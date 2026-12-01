using MediatR;
using ViewModels;

namespace Queries.EmployeeInfo;

public record GetProfessionalQualificationReportRequest(GenericReportRequest Request)
    : IRequest<ScopedReportResult<GenericReportRow>>
{
    public string? CurrentUserId { get; init; }
}
