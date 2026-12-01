using MediatR;

namespace Queries.CalendarEventInfo
{
    // UserId scopes the result to the calling user's own events only.
    public record GetAllCalendarEventInfo(string UserId) : IRequest<IQueryable<rab.Models.CalendarEventInfo>>;
}
