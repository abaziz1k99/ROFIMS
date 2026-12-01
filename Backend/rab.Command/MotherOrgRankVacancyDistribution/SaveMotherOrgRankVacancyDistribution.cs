using MediatR;
using rab.Models;
using ViewModels;

namespace Commands.MotherOrgRankVacancyDistribution
{
    public record SaveMotherOrgRankVacancyDistribution(rab.Models.MotherOrgRankVacancyDistribution Model) : IRequest<ResultViewModel>;
}
