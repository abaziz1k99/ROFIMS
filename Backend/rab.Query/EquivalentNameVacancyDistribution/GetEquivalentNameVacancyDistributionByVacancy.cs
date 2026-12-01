using MediatR;
using System.Linq;

namespace Queries.EquivalentNameVacancyDistribution
{
    public record GetEquivalentNameVacancyDistributionByVacancy(int OrgId, int EquivalentNameId) : IRequest<IQueryable<rab.Models.EquivalentNameVacancyDistribution>>;
}
