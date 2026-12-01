using System;
using rab.Models;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Collections.Generic;
using Commands.MovementInfo;
using Interfaces;
using Queries.MovementInfo;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class MovementInfoController : ControllerBase
    {
        private IMediator mediator;
        private readonly IMovementGeneratedNotifier movementNotifier;
        public MovementInfoController(IMediator _mediator, IMovementGeneratedNotifier _movementNotifier)
        {
            mediator = _mediator;
            movementNotifier = _movementNotifier;
        }

        [HttpGet]
        public async Task<IQueryable<MovementInfo>> GetAll()
        {
            var data = new GetAllMovementInfo();
            return await mediator.Send(data);
        }

        /// <summary>
        /// Gets the movement list with server-side filtering and pagination.
        /// Filter: SearchText (LetterNo contains), MoveOrderType, DateFrom/DateTo (LetterDate range,
        /// falling back to CreatedDate when LetterDate is null).
        /// Body: { "pagination": { "page_no", "row_per_page" }, "filter": { ... } }.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<object>> GetPaginatedFiltered([FromBody] MovementInfoPaginatedFilterRequest request)
        {
            if (request?.Pagination == null)
                return BadRequest("Pagination is required.");
            var mediatorReq = new GetMovementInfoPaginatedFiltered(
                request.Pagination,
                request.Filter ?? new MovementInfoFilterRequest())
            { CurrentUserId = GetCurrentUserId() };
            var (items, totalCount) = await mediator.Send(mediatorReq);
            var pg = request.Pagination;
            var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pg.row_per_page);
            return Ok(new { datalist = items, pages = new { Rows = totalCount, TotalPages = totalPages } });
        }

        private string? GetCurrentUserId()
        {
            return User?.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/userdata")?.Value
                ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User?.FindFirst("sub")?.Value
                ?? User?.FindFirst("Id")?.Value;
        }

        [HttpGet("{MovementId}")]
        public async Task<IQueryable<MovementInfo>> GetFilteredByKeysAsyn(Int32 MovementId)
        {
            var data = new GetMovementInfoOnKeys(MovementId);
            return await mediator.Send(data);
        }

        [HttpGet("{MovementId}")]
        public async Task<IQueryable<MovementInfo>> GetOnConditionAsyn(Int32 MovementId)
        {
            var data = new GetMovementInfoOnCondition(x => x.MovementId == MovementId);
            return await mediator.Send(data);
        }

        /// <summary>
        /// Lookup a movement by its opaque PublicToken (used by the QR-code URL).
        /// Token-based access keeps the URL unguessable; the route is still
        /// behind the Bearer auth scheme so only logged-in users can resolve it.
        /// </summary>
        [HttpGet("{token}")]
        public async Task<IQueryable<MovementInfo>> GetByPublicToken(string token)
        {
            var data = new GetMovementInfoOnCondition(x => x.PublicToken == token);
            return await mediator.Send(data);
        }

        /// <summary>
        /// Returns all movements in which the given employee appears (as a row in the
        /// EmployeeIds JSON array), joined with reason / destined-unit lookup names.
        /// Used by the member-profile page's Permanent / Temporary movement-history tables.
        /// </summary>
        [HttpGet("{employeeId}")]
        public async Task<ActionResult<List<ViewModels.MovementInfoByEmployeeDto>>> GetByEmployeeId(int employeeId)
        {
            var data = new GetMovementInfoByEmployeeId(employeeId);
            return await mediator.Send(data);
        }

        [HttpPost]
        public async Task<IActionResult> SaveAsyn([FromBody] MovementInfo model)
        {
            var responses = await mediator.Send(new InsertMovementInfo(model));
            if (responses.StatusCode < 200 || responses.StatusCode >= 300)
            {
                // Surface the validation message as { message } so the frontend's
                // err.error.message picks it up.
                return StatusCode(responses.StatusCode, new { message = responses.Description });
            }

            // Notify every user whose org-tree scope covers the destined RAB unit.
            // Best-effort: a notification failure must never fail the save.
            try { await movementNotifier.NotifyScopeUsersAsync(model); }
            catch { /* logged inside the notifier */ }

            HttpContext.Response.StatusCode = responses.StatusCode;
            return Ok(responses);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAsyn([FromBody] MovementInfo model)
        {
            var responses = await mediator.Send(new UpdateMovementInfo(model));
            if (responses.StatusCode < 200 || responses.StatusCode >= 300)
            {
                return StatusCode(responses.StatusCode, new { message = responses.Description });
            }
            HttpContext.Response.StatusCode = responses.StatusCode;
            return Ok(responses);
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] MovementInfo model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new SaveUpdateMovementInfo(x => x.MovementId == model.MovementId, model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }

        [HttpPost]
        public async Task<ResultViewModel> RecordReturn([FromBody] RecordMovementReturnRequest model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new RecordMovementReturn(model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }

        [HttpDelete("{MovementId}")]
        public async Task<ResultViewModel> DeleteAsyn(Int32 MovementId)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new DeleteMovementInfo(MovementId);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }
    }
}
