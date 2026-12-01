using MediatR;

namespace Queries.CalendarEventInfo
{
    // UserId scopes the lookup so a user cannot fetch another user's event by id.
    public record GetCalendarEventInfoOnKeys(int CalendarEventId, string UserId) : IRequest<IQueryable<rab.Models.CalendarEventInfo>>;
}
