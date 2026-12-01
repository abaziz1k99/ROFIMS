using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using ViewModels;

namespace Handler.EmployeeInfo;

public class GetMemberAppointmentReportHandler
    : IRequestHandler<GetMemberAppointmentReportRequest, ScopedReportResult<MemberAppointmentReportRow>>
{
    private readonly IReportQuery _query;

    public GetMemberAppointmentReportHandler(IReportQuery query)
    {
        _query = query;
    }

    public async Task<ScopedReportResult<MemberAppointmentReportRow>> Handle(
        GetMemberAppointmentReportRequest request,
        CancellationToken cancellationToken)
    {
        return await _query.GetMemberAppointmentReportAsync(request.Request, request.CurrentUserId, cancellationToken);
    }
}
