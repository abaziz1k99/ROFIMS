using MediatR;
using System.Linq.Expressions;namespace Queries.AdditionalRemarksInfo
{

	public record GetConfidentialRemarksInfoByEmployeeId(Int32 EmployeeID): IRequest<IQueryable<rab.Models.AdditionalRemarksInfo>>;

}
