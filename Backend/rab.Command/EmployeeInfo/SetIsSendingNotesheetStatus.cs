using MediatR;
using ViewModels;

namespace Commands.EmployeeInfo
{
    public record SetIsSendingNotesheetStatus(int EmployeeId, string IsSendingNotesheetStatus, string SendingRemark = null, string SendingRemarkType = null) : IRequest<ResultViewModel>;
}
