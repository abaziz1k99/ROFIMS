using MediatR;
using rab.Models;
using ViewModels;

namespace Commands.MotherOrgRankVacancy
{
    public record UpdateMotherOrgRankVacancy(rab.Models.MotherOrgRankVacancy Model) : IRequest<ResultViewModel>;
}
