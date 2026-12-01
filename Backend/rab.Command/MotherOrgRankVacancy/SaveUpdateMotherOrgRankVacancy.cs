using MediatR;
using System.Linq.Expressions;
using rab.Models;
using ViewModels;

namespace Commands.MotherOrgRankVacancy
{
    public record SaveUpdateMotherOrgRankVacancy(Expression<Func<rab.Models.MotherOrgRankVacancy, bool>> Expression, rab.Models.MotherOrgRankVacancy Model) : IRequest<ResultViewModel>;
}
