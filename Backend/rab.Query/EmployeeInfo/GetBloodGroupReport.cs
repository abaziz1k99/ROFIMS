using MediatR;
using ViewModels;

namespace Queries.EmployeeInfo;

public record GetBloodGroupReportRequest(BloodGroupReportRequest Request)
    : IRequest<ScopedReportResult<BloodGroupReportRow>>
{
    public string? CurrentUserId { get; init; }
}
