using System;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Queries.CalendarEventInfo;

namespace Handler.CalendarEventInfo
{
    public class GetAllCalendarEventInfoHandler : IRequestHandler<GetAllCalendarEventInfo, IQueryable<rab.Models.CalendarEventInfo>>
    {
        private readonly ICalendarEventInfo _repo;

        public GetAllCalendarEventInfoHandler(ICalendarEventInfo repo)
        {
            _repo = repo;
        }

        public async Task<IQueryable<rab.Models.CalendarEventInfo>> Handle(GetAllCalendarEventInfo request, CancellationToken cancellationToken)
        {
            // Only return the calling user's own events. An empty UserId matches nothing (fail closed).
            return await _repo.FindByConditionAsync(x => x.CreatedBy == request.UserId);
        }
    }
}
