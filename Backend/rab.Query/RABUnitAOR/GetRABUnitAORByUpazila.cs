using MediatR;
using System.Linq;

namespace Queries.RABUnitAOR
{
    public record GetRABUnitAORByUpazila(int UpazilaId) : IRequest<IQueryable<rab.Models.RABUnitAOR>>;
}
