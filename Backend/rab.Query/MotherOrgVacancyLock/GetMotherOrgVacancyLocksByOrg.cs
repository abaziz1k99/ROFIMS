using MediatR;
using System.Linq;

namespace Queries.MotherOrgVacancyLock
{
    public record GetMotherOrgVacancyLocksByOrg(int OrgId) : IRequest<IQueryable<rab.Models.MotherOrgVacancyLock>>;
}
