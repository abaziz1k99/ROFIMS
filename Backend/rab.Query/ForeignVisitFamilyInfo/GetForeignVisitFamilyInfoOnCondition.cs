using MediatR;
using System.Linq.Expressions;namespace Queries.ForeignVisitFamilyInfo
{

	public record GetForeignVisitFamilyInfoOnCondition(Expression<Func<rab.Models.ForeignVisitFamilyInfo, bool>> expression): IRequest<IQueryable<rab.Models.ForeignVisitFamilyInfo>>;

}
