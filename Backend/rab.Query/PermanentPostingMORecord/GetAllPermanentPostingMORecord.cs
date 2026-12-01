using MediatR;

namespace Queries.PermanentPostingMORecord
{
    public record GetAllPermanentPostingMORecord() : IRequest<IQueryable<rab.Models.PermanentPostingMORecord>>;
}
