using MediatR;
using ViewModels;

namespace Commands.MotherOrgRankVacancy
{
    public record DeleteMotherOrgRankVacancy(int OrgId, int MotherOrgRankId) : IRequest<ResultViewModel>;
}
