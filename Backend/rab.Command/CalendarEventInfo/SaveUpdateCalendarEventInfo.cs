using System;
using System.Linq.Expressions;
using rab.Models;
using ViewModels;
using MediatR;

namespace Commands.CalendarEventInfo
{
    // UserId is the authenticated caller; the handler stamps it on insert and rejects
    // updates to events they do not own.
    public record SaveUpdateCalendarEventInfo(Expression<Func<rab.Models.CalendarEventInfo, bool>> Expression, rab.Models.CalendarEventInfo Model, string UserId) : IRequest<ResultViewModel>;
}
