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
    public class SaveUpdateCalendarEventInfoHandler : IRequestHandler<SaveUpdateCalendarEventInfo, ResultViewModel>
    {
        private readonly ICalendarEventInfo _repo;

        public SaveUpdateCalendarEventInfoHandler(ICalendarEventInfo repo)
        {
            _repo = repo;
        }

        public async Task<ResultViewModel> Handle(SaveUpdateCalendarEventInfo request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.UserId))
                return new ResultViewModel { StatusCode = 401, Description = "Not authenticated." };

            var now = DateTimeOffset.UtcNow;

            // Insert path.
            if (request.Model.CalendarEventId <= 0)
            {
                request.Model.CalendarEventId = 0;
                request.Model.CreatedBy = request.UserId;
                request.Model.LastUpdatedBy = request.UserId;
                request.Model.CreatedDate = now;
                request.Model.Lastupdate = now;
                return await _repo.SaveUpdateAsync(request.Expression, request.Model);
            }

            // Update path: reject events the caller does not own (404, without revealing existence).
            var existing = (await _repo.FindByConditionAsync(x => x.CalendarEventId == request.Model.CalendarEventId))
                .FirstOrDefault();
            if (existing == null || existing.CreatedBy != request.UserId)
                return new ResultViewModel { StatusCode = 404, Description = "Event not found." };

            // Preserve original ownership/creation; only the last-update audit moves.
            request.Model.CreatedBy = existing.CreatedBy;
            request.Model.CreatedDate = existing.CreatedDate;
            request.Model.LastUpdatedBy = request.UserId;
            request.Model.Lastupdate = now;

            return await _repo.SaveUpdateAsync(request.Expression, request.Model);
        }
    }
}
