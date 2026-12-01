using MediatR;
using System.Linq.Expressions;namespace Queries.EducationInfo
{

	public record GetEducationInfoOnCondition(Expression<Func<rab.Models.EducationInfo, bool>> expression): IRequest<IQueryable<rab.Models.EducationInfo>>;

}
