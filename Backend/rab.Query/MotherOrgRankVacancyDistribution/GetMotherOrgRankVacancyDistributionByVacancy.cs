using MediatR;
using System.Linq;
using System.Linq.Expressions;

namespace Queries.MotherOrgRankVacancyDistribution
{
    public record GetMotherOrgRankVacancyDistributionByVacancy(int OrgId, int MotherOrgRankId) : IRequest<IQueryable<rab.Models.MotherOrgRankVacancyDistribution>>;
}
