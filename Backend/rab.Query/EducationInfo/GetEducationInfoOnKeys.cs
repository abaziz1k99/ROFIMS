using MediatR;
using System.Linq.Expressions;namespace Queries.EducationInfo
{

	public record GetEducationInfoOnKeys(Int32 EmployeeId,Int32 EducationId): IRequest<IQueryable<rab.Models.EducationInfo>>;

}
