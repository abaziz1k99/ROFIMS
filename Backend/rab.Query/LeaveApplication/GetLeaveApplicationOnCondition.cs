using System.Linq.Expressions;
using MediatR;

namespace Queries.LeaveApplication
{
    public record GetLeaveApplicationOnCondition(Expression<Func<rab.Models.LeaveApplication, bool>> Expression) : IRequest<IQueryable<rab.Models.LeaveApplication>>;
}
