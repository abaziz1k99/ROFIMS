using MediatR;
using System.Linq.Expressions;namespace Queries.NomineeInfo
{

	public record GetNomineeInfoOnKeys(Int32 EmployeeID,Int32 FMID): IRequest<IQueryable<rab.Models.NomineeInfo>>;

}
