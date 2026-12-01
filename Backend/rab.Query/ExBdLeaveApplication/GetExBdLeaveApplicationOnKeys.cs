using MediatR;
using System.Linq.Expressions;namespace Queries.ExBdLeaveApplication
{

	public record GetExBdLeaveApplicationOnKeys(Int32 ExBdLeaveApplicationId): IRequest<IQueryable<rab.Models.ExBdLeaveApplication>>;

}
