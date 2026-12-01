using MediatR;
using System.Linq.Expressions;namespace Queries.ExBdLeaveApplication
{

	public record GetExBdLeaveApplicationOnCondition(Expression<Func<rab.Models.ExBdLeaveApplication, bool>> expression): IRequest<IQueryable<rab.Models.ExBdLeaveApplication>>;

}
