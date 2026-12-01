using MediatR;
using System.Linq.Expressions;namespace Queries.BankAccInfo
{

	public record GetBankAccInfoOnCondition(Expression<Func<rab.Models.BankAccInfo, bool>> expression): IRequest<IQueryable<rab.Models.BankAccInfo>>;

}
