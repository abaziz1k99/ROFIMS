using MediatR;
namespace Queries.PermanentPostingJoineeDetail
{ public record GetPermanentPostingJoineeDetailOnKeys(int Id) : IRequest<IQueryable<rab.Models.PermanentPostingJoineeDetail>>; }
