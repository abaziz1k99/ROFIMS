using MediatR;

namespace Queries.LeaveApplication
{
    public record GetAllLeaveApplication() : IRequest<IQueryable<rab.Models.LeaveApplication>>;
}
