using MediatR;
using System.Linq;

namespace Queries.MotherOrgRankVacancyDistribution
{
    public record GetAllMotherOrgRankVacancyDistribution() : IRequest<IQueryable<rab.Models.MotherOrgRankVacancyDistribution>>;
}
