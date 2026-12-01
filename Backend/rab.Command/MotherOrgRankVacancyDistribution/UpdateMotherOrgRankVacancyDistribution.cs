using MediatR;
using rab.Models;
using ViewModels;

namespace Commands.MotherOrgRankVacancyDistribution
{
    public record UpdateMotherOrgRankVacancyDistribution(rab.Models.MotherOrgRankVacancyDistribution Model) : IRequest<ResultViewModel>;
}
