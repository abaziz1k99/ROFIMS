using MediatR;
using ViewModels;

namespace Commands.EquivalentNameVacancyDistribution
{
    public record DeleteEquivalentNameVacancyDistribution(int Id) : IRequest<ResultViewModel>;
}
