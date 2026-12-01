using System;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Queries.CalendarEventInfo;

namespace Handler.CalendarEventInfo
{
    public class GetCalendarEventInfoByDateRangeHandler : IRequestHandler<GetCalendarEventInfoByDateRange, IQueryable<rab.Models.CalendarEventInfo>>
    {
        private readonly ICalendarEventInfo _repo;

        public GetCalendarEventInfoByDateRangeHandler(ICalendarEventInfo repo)
        {
            _repo = repo;
        }

        public async Task<IQueryable<rab.Models.CalendarEventInfo>> Handle(GetCalendarEventInfoByDateRange request, CancellationToken cancellationToken)
        {
            // Only return the calling user's own events in the range. Empty UserId matches nothing (fail closed).
            return await _repo.FindByConditionAsync(x =>
                x.CreatedBy == request.UserId &&
                x.StartDate >= request.Start && x.StartDate <= request.End);
        }
    }
}
