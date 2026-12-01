using MediatR;
using ViewModels;

namespace Commands.LeaveApplication
{
    public record ApproveLeaveApplication(int LeaveApplicationId, int EmployeeId, string Remark) : IRequest<ResultViewModel>;
}
