using System;
using MediatR;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Interfaces;
using ViewModels;
using rab.Models;
using Commands.CalendarEventInfo;

namespace Handler.CalendarEventInfo
{
    public class UpdateCalendarEventInfoHandler : IRequestHandler<UpdateCalendarEventInfo, ResultViewModel>
    {
        private readonly ICalendarEventInfo _repo;
        private readonly Entity _db;

        public UpdateCalendarEventInfoHandler(ICalendarEventInfo repo, Entity db)
        {
            _repo = repo;
            _db = db;
        }

        public async Task<ResultViewModel> Handle(UpdateCalendarEventInfo request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.UserId))
                return new ResultViewModel { StatusCode = 401, Description = "Not authenticated." };

            // No-tracking ownership check so the repository can attach the model without an EF key conflict.
            var existing = await _db.CalendarEventInfo
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.CalendarEventId == request.Model.CalendarEventId, cancellationToken);
            if (existing == null || existing.CreatedBy != request.UserId)
                return new ResultViewModel { StatusCode = 404, Description = "Event not found." };

            // Preserve original ownership/creation; only the last-update audit moves.
            request.Model.CreatedBy = existing.CreatedBy;
            request.Model.CreatedDate = existing.CreatedDate;
            request.Model.LastUpdatedBy = request.UserId;
            request.Model.Lastupdate = DateTimeOffset.UtcNow;

            return await _repo.UpdateAsync(request.Model);
        }
    }
}
