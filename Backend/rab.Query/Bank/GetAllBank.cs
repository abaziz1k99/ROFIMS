using MediatR;
using System.Linq.Expressions;namespace Queries.Bank
{

	public record GetAllBank(): IRequest<IQueryable<rab.Models.Bank>>;

}
