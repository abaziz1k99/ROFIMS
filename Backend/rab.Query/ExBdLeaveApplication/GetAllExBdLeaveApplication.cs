using MediatR;
using System.Linq.Expressions;namespace Queries.ExBdLeaveApplication
{

	public record GetAllExBdLeaveApplication(): IRequest<IQueryable<rab.Models.ExBdLeaveApplication>>;

}
