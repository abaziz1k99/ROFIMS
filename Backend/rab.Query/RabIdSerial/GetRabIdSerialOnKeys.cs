using MediatR;
using System.Linq.Expressions;namespace Queries.RabIdSerial
{

	public record GetRabIdSerialOnKeys(Int32 RabIdSerialId): IRequest<IQueryable<rab.Models.RabIdSerial>>;

}
