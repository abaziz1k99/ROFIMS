using System;
using ViewModels;
using MediatR;

namespace Commands.CalendarEventInfo
{
    // UserId is the authenticated caller; the handler deletes only events they own.
    public record DeleteCalendarEventInfo(int CalendarEventId, string UserId) : IRequest<ResultViewModel>;
}
