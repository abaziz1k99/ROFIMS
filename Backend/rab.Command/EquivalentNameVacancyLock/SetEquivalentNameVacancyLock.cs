using MediatR;
using rab.Models;
using ViewModels;

namespace Commands.EquivalentNameVacancyLock
{
    public record SetEquivalentNameVacancyLock(rab.Models.EquivalentNameVacancyLock Model) : IRequest<ResultViewModel>;
}
