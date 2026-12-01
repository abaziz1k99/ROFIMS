using MediatR;
namespace Queries.PermanentPostingJoineeDetail
{ public record GetAllPermanentPostingJoineeDetail() : IRequest<IQueryable<rab.Models.PermanentPostingJoineeDetail>>; }
