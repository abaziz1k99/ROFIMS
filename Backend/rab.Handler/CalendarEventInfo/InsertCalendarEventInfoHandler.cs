using System;
using MediatR;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using ViewModels;
using Commands.CalendarEventInfo;

namespace Handler.CalendarEventInfo
{
    public class InsertCalendarEventInfoHandler : IRequestHandler<InsertCalendarEventInfo, ResultViewModel>
    {
        private readonly ICalendarEventInfo _repo;

        public InsertCalendarEventInfoHandler(ICalendarEventInfo repo)
        {
            _repo = repo;
        }

        public async Task<ResultViewModel> Handle(InsertCalendarEventInfo request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.UserId))
                return new ResultViewModel { StatusCode = 401, Description = "Not authenticated." };

            if (request.Model.CalendarEventId > 0)
                request.Model.CalendarEventId = 0;

            // Ownership is server-controlled: stamp the authenticated user, never trust the client payload.
            var now = DateTimeOffset.UtcNow;
            request.Model.CreatedBy = request.UserId;
            request.Model.LastUpdatedBy = request.UserId;
            request.Model.CreatedDate = now;
            request.Model.Lastupdate = now;

            return await _repo.SaveAsync(request.Model);
        }
    }
}
