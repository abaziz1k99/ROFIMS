using MediatR;
using System.Linq.Expressions;namespace Queries.PersonalInfo
{

	public record GetPersonalInfoOnCondition(Expression<Func<rab.Models.PersonalInfo, bool>> expression): IRequest<IQueryable<rab.Models.PersonalInfo>>;

}
