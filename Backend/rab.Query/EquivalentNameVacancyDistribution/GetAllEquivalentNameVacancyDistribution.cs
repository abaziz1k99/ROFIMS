using MediatR;
using System.Linq;

namespace Queries.EquivalentNameVacancyDistribution
{
    public record GetAllEquivalentNameVacancyDistribution() : IRequest<IQueryable<rab.Models.EquivalentNameVacancyDistribution>>;
}
