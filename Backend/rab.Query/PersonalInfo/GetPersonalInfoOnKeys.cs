using MediatR;
using System.Linq.Expressions;namespace Queries.PersonalInfo
{

	public record GetPersonalInfoOnKeys(Int32 EmployeeID): IRequest<IQueryable<rab.Models.PersonalInfo>>;

}
