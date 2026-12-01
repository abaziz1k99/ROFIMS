using MediatR;
using rab.Models;
using ViewModels;

namespace Commands.EquivalentNameVacancyDistribution
{
    public record SaveEquivalentNameVacancyDistribution(rab.Models.EquivalentNameVacancyDistribution Model) : IRequest<ResultViewModel>;
}
