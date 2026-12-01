using MediatR;
using ViewModels;

namespace Commands.MotherOrgRankVacancyDistribution
{
    public record DeleteMotherOrgRankVacancyDistribution(int Id) : IRequest<ResultViewModel>;
}
