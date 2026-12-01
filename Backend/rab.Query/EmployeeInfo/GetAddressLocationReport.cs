using MediatR;
using ViewModels;

namespace Queries.EmployeeInfo;

public record GetAddressLocationReportRequest(AddressLocationReportRequest Request)
    : IRequest<AddressLocationReportResult>
{
    /// <summary>
    /// JWT-derived identity user id. Set server-side in the controller so the
    /// handler can resolve the caller's org + member-type access lists.
    /// </summary>
    public string? CurrentUserId { get; init; }
}
