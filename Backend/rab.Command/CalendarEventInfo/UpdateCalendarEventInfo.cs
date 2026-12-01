using System;
using rab.Models;
using ViewModels;
using MediatR;

namespace Commands.CalendarEventInfo
{
    // UserId is the authenticated caller; the handler rejects updates to events they do not own.
    public record UpdateCalendarEventInfo(rab.Models.CalendarEventInfo Model, string UserId) : IRequest<ResultViewModel>;
}
