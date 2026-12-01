using MediatR;
using System.Linq.Expressions;namespace Queries.ForeignVisitInfo
{

	public record GetForeignVisitInfoOnKeys(Int32 EmployeeId,Int32 ForeignVisitId): IRequest<IQueryable<rab.Models.ForeignVisitInfo>>;

}
