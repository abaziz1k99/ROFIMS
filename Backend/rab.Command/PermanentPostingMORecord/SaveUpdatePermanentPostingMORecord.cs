using MediatR;
using System.Linq.Expressions;
using ViewModels;

namespace Commands.PermanentPostingMORecord
{
    public record SaveUpdatePermanentPostingMORecord(
        Expression<Func<rab.Models.PermanentPostingMORecord, bool>> expression,
        rab.Models.PermanentPostingMORecord Model) : IRequest<ResultViewModel>;
}
