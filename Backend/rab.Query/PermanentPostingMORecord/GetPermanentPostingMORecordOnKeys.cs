using MediatR;

namespace Queries.PermanentPostingMORecord
{
    public record GetPermanentPostingMORecordOnKeys(int Id) : IRequest<IQueryable<rab.Models.PermanentPostingMORecord>>;
}
