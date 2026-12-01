using MediatR;
using System.Linq.Expressions;namespace Queries.NomineeInfo
{

	public record GetNomineeInfoOnCondition(Expression<Func<rab.Models.NomineeInfo, bool>> expression): IRequest<IQueryable<rab.Models.NomineeInfo>>;

}
