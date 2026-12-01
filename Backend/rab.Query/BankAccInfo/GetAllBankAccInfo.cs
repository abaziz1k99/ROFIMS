using MediatR;
using System.Linq.Expressions;namespace Queries.BankAccInfo
{

	public record GetAllBankAccInfo(): IRequest<IQueryable<rab.Models.BankAccInfo>>;

}
