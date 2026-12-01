using MediatR;
using ViewModels;

namespace Queries.EmployeeInfo;

public record GetMemberAppointmentReportRequest(MemberAppointmentReportRequest Request)
    : IRequest<ScopedReportResult<MemberAppointmentReportRow>>
{
    /// <summary>JWT-derived identity user id; set by the controller. Drives the access-scope resolution in the handler/query.</summary>
    public string? CurrentUserId { get; init; }
}
