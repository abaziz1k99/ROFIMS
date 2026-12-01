using MediatR;

namespace Queries.PreviousRABServiceInfo
{
    public record GetPreviousRABServiceInfoOnKeys(Int32 EmployeeID, Int32 PreviousRABServiceID) : IRequest<IQueryable<rab.Models.PreviousRABServiceInfo>>;
}
