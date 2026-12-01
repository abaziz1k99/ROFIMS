using MediatR;
using rab.Models;
using ViewModels;

namespace Commands.MotherOrgVacancyLock
{
    public record SetMotherOrgVacancyLock(rab.Models.MotherOrgVacancyLock Model) : IRequest<ResultViewModel>;
}
