using MediatR;

namespace Queries.PreviousRABServiceInfo
{
    public record GetAllPreviousRABServiceInfo() : IRequest<IQueryable<rab.Models.PreviousRABServiceInfo>>;
}
