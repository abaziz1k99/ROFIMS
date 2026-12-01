using MediatR;
using rab.Models;
using ViewModels;

namespace Commands.EquivalentNameVacancyDistribution
{
    public record UpdateEquivalentNameVacancyDistribution(rab.Models.EquivalentNameVacancyDistribution Model) : IRequest<ResultViewModel>;
}
