using MediatR;
using System.Linq.Expressions;namespace Queries.ForeignVisitFamilyInfo
{

	public record GetForeignVisitFamilyInfoOnKeys(Int32 EmployeeId,Int32 ForeignVisitFamilyId): IRequest<IQueryable<rab.Models.ForeignVisitFamilyInfo>>;

}
