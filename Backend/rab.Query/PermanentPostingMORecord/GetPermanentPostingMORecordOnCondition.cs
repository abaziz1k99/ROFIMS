using MediatR;
using System.Linq.Expressions;

namespace Queries.PermanentPostingMORecord
{
    public record GetPermanentPostingMORecordOnCondition(
        Expression<Func<rab.Models.PermanentPostingMORecord, bool>> expression)
        : IRequest<IQueryable<rab.Models.PermanentPostingMORecord>>;
}
