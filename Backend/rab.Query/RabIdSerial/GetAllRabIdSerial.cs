using MediatR;
using System.Linq.Expressions;namespace Queries.RabIdSerial
{

	public record GetAllRabIdSerial(): IRequest<IQueryable<rab.Models.RabIdSerial>>;

}
