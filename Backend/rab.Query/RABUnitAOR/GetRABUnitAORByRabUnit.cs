using MediatR;
using System.Linq;

namespace Queries.RABUnitAOR
{
    public record GetRABUnitAORByRabUnit(int RabUnitId) : IRequest<IQueryable<rab.Models.RABUnitAOR>>;
}
