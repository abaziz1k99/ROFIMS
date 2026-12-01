using MediatR;
using System.Linq.Expressions;namespace Queries.AdditionalRemarksInfo
{

	public record GetAdditionalRemarksInfoByEmployeeId(Int32 EmployeeID): IRequest<IQueryable<rab.Models.AdditionalRemarksInfo>>;

}
