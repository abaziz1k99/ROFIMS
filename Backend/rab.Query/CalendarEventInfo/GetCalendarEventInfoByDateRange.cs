using System;
using MediatR;

namespace Queries.CalendarEventInfo
{
    // UserId scopes the result to the calling user's own events only.
    public record GetCalendarEventInfoByDateRange(DateTimeOffset Start, DateTimeOffset End, string UserId) : IRequest<IQueryable<rab.Models.CalendarEventInfo>>;
}
