using MediatR;
using rab.Models;
using ViewModels;

namespace Commands.MotherOrgRankVacancy
{
    public record InsertMotherOrgRankVacancy(rab.Models.MotherOrgRankVacancy Model) : IRequest<ResultViewModel>;
}
