using MediatR;
using System.Linq.Expressions;namespace Queries.EmployeeInfo
{

	public record GetEmployeeInfoOnCondition(Expression<Func<rab.Models.EmployeeInfo, bool>> expression): IRequest<IQueryable<rab.Models.EmployeeInfo>>;

}
