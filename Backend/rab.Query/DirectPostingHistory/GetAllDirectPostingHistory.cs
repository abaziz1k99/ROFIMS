using MediatR;

namespace Queries.DirectPostingHistory
{
    public record GetAllDirectPostingHistory() : IRequest<IQueryable<rab.Models.DirectPostingHistory>>;
}
