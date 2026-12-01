using MediatR;
using ViewModels;

namespace Commands.LeaveApplication
{
    public record DeleteLeaveApplication(int LeaveApplicationId) : IRequest<ResultViewModel>;
}
