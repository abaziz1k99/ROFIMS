using System;
using rab.Models;
using ViewModels;
using MediatR;

namespace Commands.CalendarEventInfo
{
    // UserId is the authenticated owner; the handler stamps it onto CreatedBy/LastUpdatedBy.
    public record InsertCalendarEventInfo(rab.Models.CalendarEventInfo Model, string UserId) : IRequest<ResultViewModel>;
}
