using MediatR;
using System.Linq;

namespace Queries.EquivalentNameVacancyLock
{
    public record GetEquivalentNameVacancyLocksByOrg(int OrgId) : IRequest<IQueryable<rab.Models.EquivalentNameVacancyLock>>;
}
