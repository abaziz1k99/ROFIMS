using MediatR;
using System.Linq.Expressions;namespace Queries.RabIdSerial
{

	public record GetRabIdSerialOnCondition(Expression<Func<rab.Models.RabIdSerial, bool>> expression): IRequest<IQueryable<rab.Models.RabIdSerial>>;

}
