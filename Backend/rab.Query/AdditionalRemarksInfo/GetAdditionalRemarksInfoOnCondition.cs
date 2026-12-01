using MediatR;
using System.Linq.Expressions;namespace Queries.AdditionalRemarksInfo
{

	public record GetAdditionalRemarksInfoOnCondition(Expression<Func<rab.Models.AdditionalRemarksInfo, bool>> expression): IRequest<IQueryable<rab.Models.AdditionalRemarksInfo>>;

}
