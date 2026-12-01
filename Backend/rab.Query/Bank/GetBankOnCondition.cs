using MediatR;
using System.Linq.Expressions;namespace Queries.Bank
{

	public record GetBankOnCondition(Expression<Func<rab.Models.Bank, bool>> expression): IRequest<IQueryable<rab.Models.Bank>>;

}
