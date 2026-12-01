using MediatR;
using rab.Models;
using ViewModels;

namespace Commands.LeaveApplication
{
    public record InsertLeaveApplication(rab.Models.LeaveApplication Model) : IRequest<ResultViewModel>;
}
