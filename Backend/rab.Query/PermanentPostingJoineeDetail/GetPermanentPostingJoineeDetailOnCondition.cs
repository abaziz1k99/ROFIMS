using MediatR; using System.Linq.Expressions;
namespace Queries.PermanentPostingJoineeDetail
{ public record GetPermanentPostingJoineeDetailOnCondition(Expression<Func<rab.Models.PermanentPostingJoineeDetail, bool>> expression) : IRequest<IQueryable<rab.Models.PermanentPostingJoineeDetail>>; }
