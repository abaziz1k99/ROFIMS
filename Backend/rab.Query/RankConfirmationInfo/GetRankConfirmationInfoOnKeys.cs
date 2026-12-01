using MediatR;
using System.Linq.Expressions;namespace Queries.RankConfirmationInfo
{

	public record GetRankConfirmationInfoOnKeys(Int32 EmployeeId,Int32 RankConfirmId): IRequest<IQueryable<rab.Models.RankConfirmationInfo>>;

}
