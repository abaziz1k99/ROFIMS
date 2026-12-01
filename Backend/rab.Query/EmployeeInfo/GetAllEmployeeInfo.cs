using MediatR;
using System.Linq.Expressions;namespace Queries.EmployeeInfo
{

	public record GetAllEmployeeInfo(): IRequest<IQueryable<rab.Models.EmployeeInfo>>;

}
