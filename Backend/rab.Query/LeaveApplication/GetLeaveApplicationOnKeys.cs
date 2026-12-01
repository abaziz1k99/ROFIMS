using System.Linq.Expressions;
using MediatR;

namespace Queries.LeaveApplication
{
    public record GetLeaveApplicationOnKeys(int LeaveApplicationId) : IRequest<IQueryable<rab.Models.LeaveApplication>>;
}
