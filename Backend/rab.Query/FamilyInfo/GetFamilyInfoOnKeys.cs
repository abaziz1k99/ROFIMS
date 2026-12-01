using MediatR;
using System.Linq.Expressions;namespace Queries.FamilyInfo
{

	public record GetFamilyInfoOnKeys(Int32 EmployeeId,Int32 FMID): IRequest<IQueryable<rab.Models.FamilyInfo>>;

}
