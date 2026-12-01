using MediatR;
using System.Linq.Expressions;namespace Queries.FamilyInfo
{

	public record GetFamilyInfoOnCondition(Expression<Func<rab.Models.FamilyInfo, bool>> expression): IRequest<IQueryable<rab.Models.FamilyInfo>>;

}
