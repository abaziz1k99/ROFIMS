using MediatR;
using System.Linq;

namespace Queries.MotherOrgRankVacancy
{
    public record GetAllMotherOrgRankVacancy() : IRequest<IQueryable<rab.Models.MotherOrgRankVacancy>>;
}
