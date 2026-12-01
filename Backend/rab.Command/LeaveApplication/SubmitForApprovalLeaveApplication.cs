using MediatR;
using ViewModels;

namespace Commands.LeaveApplication
{
    public record SubmitForApprovalLeaveApplication(int LeaveApplicationId) : IRequest<ResultViewModel>;
}
