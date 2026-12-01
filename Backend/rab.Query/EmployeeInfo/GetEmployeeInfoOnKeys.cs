using MediatR;
using System.Linq.Expressions;namespace Queries.EmployeeInfo
{

	public record GetEmployeeInfoOnKeys(Int32 EmployeeID): IRequest<IQueryable<rab.Models.EmployeeInfo>>;

}
