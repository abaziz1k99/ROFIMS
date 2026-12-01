using System;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Queries.CalendarEventInfo;

namespace Handler.CalendarEventInfo
{
    public class GetCalendarEventInfoOnKeysHandler : IRequestHandler<GetCalendarEventInfoOnKeys, IQueryable<rab.Models.CalendarEventInfo>>
    {
        private readonly ICalendarEventInfo _repo;

        public GetCalendarEventInfoOnKeysHandler(ICalendarEventInfo repo)
        {
            _repo = repo;
        }

        public async Task<IQueryable<rab.Models.CalendarEventInfo>> Handle(GetCalendarEventInfoOnKeys request, CancellationToken cancellationToken)
        {
            // Scope by owner so a user cannot fetch another user's event by guessing its id.
            return await _repo.FindByConditionAsync(x =>
                x.CalendarEventId == request.CalendarEventId && x.CreatedBy == request.UserId);
        }
    }
}
