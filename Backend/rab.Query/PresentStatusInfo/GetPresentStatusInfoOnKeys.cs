using MediatR;
using System.Linq.Expressions;namespace Queries.PresentStatusInfo
{

	public record GetPresentStatusInfoOnKeys(Int32 PresentStatusID,Int32 EmployeeID): IRequest<IQueryable<rab.Models.PresentStatusInfo>>;

}
