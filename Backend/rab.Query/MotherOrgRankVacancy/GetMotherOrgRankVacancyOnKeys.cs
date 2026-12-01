using MediatR;
using System.Linq;
using System.Linq.Expressions;

namespace Queries.MotherOrgRankVacancy
{
    public record GetMotherOrgRankVacancyOnKeys(int OrgId, int MotherOrgRankId) : IRequest<IQueryable<rab.Models.MotherOrgRankVacancy>>;
}
