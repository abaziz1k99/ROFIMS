using MediatR;
using System.Linq.Expressions;

namespace Queries.PreviousRABServiceInfo
{
    public record GetPreviousRABServiceInfoOnCondition(Expression<Func<rab.Models.PreviousRABServiceInfo, bool>> expression) : IRequest<IQueryable<rab.Models.PreviousRABServiceInfo>>;
}
