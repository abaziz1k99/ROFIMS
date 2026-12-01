using MediatR;
using System.Linq.Expressions;

namespace Queries.DirectPostingHistory
{
    public record GetDirectPostingHistoryOnCondition(Expression<Func<rab.Models.DirectPostingHistory, bool>> expression) : IRequest<IQueryable<rab.Models.DirectPostingHistory>>;
}
