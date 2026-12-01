using MediatR;
using System.Linq;
using System.Linq.Expressions;

namespace Queries.MotherOrgRankVacancy
{
    public record GetMotherOrgRankVacancyOnCondition(Expression<Func<rab.Models.MotherOrgRankVacancy, bool>> Expression) : IRequest<IQueryable<rab.Models.MotherOrgRankVacancy>>;
}
