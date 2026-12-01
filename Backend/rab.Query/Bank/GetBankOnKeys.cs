using MediatR;
using System.Linq.Expressions;namespace Queries.Bank
{

	public record GetBankOnKeys(Int32 BankId): IRequest<IQueryable<rab.Models.Bank>>;

}
