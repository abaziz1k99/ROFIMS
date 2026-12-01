using MediatR;
using ViewModels;

namespace Commands.EmployeeInfo
{
    public record EmployeeSendingItem(int EmployeeId, string InterPostingRemark = null, string InterPostingRemarkType = null);

    public record SetBulkIsSendingNotesheetStatus(
        List<EmployeeSendingItem> Employees,
        string IsSendingNotesheetStatus
    ) : IRequest<ResultViewModel>;
}
