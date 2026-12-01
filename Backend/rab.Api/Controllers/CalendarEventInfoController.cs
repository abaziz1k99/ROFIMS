using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using rab.Models;
using ViewModels;
using Commands.CalendarEventInfo;
using Queries.CalendarEventInfo;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class CalendarEventInfoController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CalendarEventInfoController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // Resolves the authenticated user's stable id from the JWT principal. Events are
        // scoped to this value (stored in CalendarEventInfo.CreatedBy) so each user only
        // ever sees / edits / deletes their own events.
        private string GetCurrentUserId()
        {
            return User?.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/userdata")?.Value
                ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User?.FindFirst("sub")?.Value
                ?? User?.FindFirst("Id")?.Value
                ?? User?.Identity?.Name
                ?? "";
        }

        [HttpGet]
        public async Task<ActionResult<List<CalendarEventInfo>>> GetAll()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();
            var query = await _mediator.Send(new GetAllCalendarEventInfo(userId));
            var list = query?.ToList() ?? new List<CalendarEventInfo>();
            return list;
        }

        [HttpGet("GetById/{CalendarEventId}")]
        public async Task<ActionResult<List<CalendarEventInfo>>> GetById(int CalendarEventId)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();
            var query = await _mediator.Send(new GetCalendarEventInfoOnKeys(CalendarEventId, userId));
            var list = query?.ToList() ?? new List<CalendarEventInfo>();
            return list;
        }

        [HttpGet]
        public async Task<ActionResult<List<CalendarEventInfo>>> GetByDateRange([FromQuery] DateTimeOffset? start, [FromQuery] DateTimeOffset? end)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();
            var startVal = start ?? DateTimeOffset.UtcNow.Date;
            var endVal = end ?? startVal.AddMonths(1);
            var query = await _mediator.Send(new GetCalendarEventInfoByDateRange(startVal, endVal, userId));
            var list = query?.ToList() ?? new List<CalendarEventInfo>();
            return list;
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] CalendarEventInfo model)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(userId))
            {
                HttpContext.Response.StatusCode = 401;
                return new ResultViewModel { StatusCode = 401, Description = "Not authenticated." };
            }
            var result = await _mediator.Send(new InsertCalendarEventInfo(model, userId));
            HttpContext.Response.StatusCode = result.StatusCode;
            return result;
        }

        [HttpPost]
        public async Task<ResultViewModel> UpdateAsyn([FromBody] CalendarEventInfo model)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(userId))
            {
                HttpContext.Response.StatusCode = 401;
                return new ResultViewModel { StatusCode = 401, Description = "Not authenticated." };
            }
            var result = await _mediator.Send(new UpdateCalendarEventInfo(model, userId));
            HttpContext.Response.StatusCode = result.StatusCode;
            return result;
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] CalendarEventInfo model)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(userId))
            {
                HttpContext.Response.StatusCode = 401;
                return new ResultViewModel { StatusCode = 401, Description = "Not authenticated." };
            }
            var result = await _mediator.Send(new SaveUpdateCalendarEventInfo(
                x => x.CalendarEventId == model.CalendarEventId, model, userId));
            HttpContext.Response.StatusCode = result.StatusCode;
            return result;
        }

        [HttpDelete("{CalendarEventId}")]
        public async Task<ResultViewModel> DeleteAsyn(int CalendarEventId)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(userId))
            {
                HttpContext.Response.StatusCode = 401;
                return new ResultViewModel { StatusCode = 401, Description = "Not authenticated." };
            }
            var result = await _mediator.Send(new DeleteCalendarEventInfo(CalendarEventId, userId));
            HttpContext.Response.StatusCode = result.StatusCode;
            return result;
        }
    }
}
