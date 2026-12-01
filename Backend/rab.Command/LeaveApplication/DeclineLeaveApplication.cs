using MediatR;
using ViewModels;

namespace Commands.LeaveApplication
{
    public record DeclineLeaveApplication(int LeaveApplicationId, int EmployeeId, string Remark) : IRequest<ResultViewModel>;
}
