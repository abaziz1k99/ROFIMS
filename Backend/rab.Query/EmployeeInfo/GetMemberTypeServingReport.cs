using MediatR;
using ViewModels;

namespace Queries.EmployeeInfo;

public record GetMemberTypeServingReportRequest(MemberTypeServingReportRequest Request)
    : IRequest<ScopedReportResult<MemberTypeServingReportRow>>
{
    public string? CurrentUserId { get; init; }
}
