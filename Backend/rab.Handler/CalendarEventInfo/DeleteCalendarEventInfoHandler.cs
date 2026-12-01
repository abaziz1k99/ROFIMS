using System;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using ViewModels;
using Commands.CalendarEventInfo;

namespace Handler.CalendarEventInfo
{
    public class DeleteCalendarEventInfoHandler : IRequestHandler<DeleteCalendarEventInfo, ResultViewModel>
    {
        private readonly ICalendarEventInfo _repo;

        public DeleteCalendarEventInfoHandler(ICalendarEventInfo repo)
        {
            _repo = repo;
        }

        public async Task<ResultViewModel> Handle(DeleteCalendarEventInfo request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.UserId))
                return new ResultViewModel { StatusCode = 401, Description = "Not authenticated." };

            // Reject deletes on events the caller does not own (404, without revealing existence).
            var existing = (await _repo.FindByConditionAsync(x => x.CalendarEventId == request.CalendarEventId))
                .FirstOrDefault();
            if (existing == null || existing.CreatedBy != request.UserId)
                return new ResultViewModel { StatusCode = 404, Description = "Event not found." };

            return await _repo.DeleteAsync(x => x.CalendarEventId == request.CalendarEventId);
        }
    }
}
