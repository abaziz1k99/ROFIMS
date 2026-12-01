using MediatR;
using rab.Models;
using ViewModels;

namespace Commands.LeaveApplication
{
    public record UpdateLeaveApplication(rab.Models.LeaveApplication Model) : IRequest<ResultViewModel>;
}
