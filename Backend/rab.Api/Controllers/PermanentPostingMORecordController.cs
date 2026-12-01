using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Commands.PermanentPostingMORecord;
using Queries.PermanentPostingMORecord;
using rab.Models;
using ViewModels;
using System.Collections.Generic;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class PermanentPostingMORecordController : ControllerBase
    {
        private readonly IMediator mediator;
        public PermanentPostingMORecordController(IMediator _mediator) => mediator = _mediator;

        /// <summary>
        /// Caller's identity user id, used to scope results to their member-type access.
        /// Same claim cascade the other access-scoped controllers use.
        /// </summary>
        private string GetCurrentUserId()
        {
            return User?.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/userdata")?.Value
                ?? User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                ?? User?.FindFirst("sub")?.Value
                ?? User?.FindFirst("Id")?.Value
                ?? User?.Identity?.Name
                ?? "";
        }

        [HttpGet]
        public async Task<IQueryable<PermanentPostingMORecord>> GetAll()
            => await mediator.Send(new GetAllPermanentPostingMORecord());

        /// <summary>Step-wise clearance status (PostedOut → ClearanceNoteSheet → ClearanceApproved) for a member.</summary>
        [HttpGet("{employeeId}")]
        public async Task<EmployeeClearanceStatusDto> GetEmployeeClearanceStatus(int employeeId)
            => await mediator.Send(new GetEmployeeClearanceStatus(employeeId));

        [HttpGet]
        public async Task<List<PermanentPostingMORecordDto>> GetAllWithEmployeeAsyn()
            => await mediator.Send(new GetAllPermanentPostingMORecordWithEmployee { CurrentUserId = GetCurrentUserId() });

        [HttpGet]
        public async Task<IActionResult> GetAllWithEmployeePaginated(
            [FromQuery] int page_no = 1,
            [FromQuery] byte row_per_page = 10,
            [FromQuery] string search = null,
            [FromQuery] DateOnly? dateFrom = null,
            [FromQuery] DateOnly? dateTo = null)
        {
            var pg = new Pagination { page_no = page_no, row_per_page = row_per_page };
            var (items, totalCount) = await mediator.Send(
                new GetAllPermanentPostingMORecordPaginated(pg, search, dateFrom, dateTo));
            var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)row_per_page);
            return Ok(new { datalist = items, pages = new { Rows = totalCount, TotalPages = totalPages } });
        }

        [HttpGet]
        public async Task<IActionResult> GetAllWithEmployeeCount(
            [FromQuery] string search = null,
            [FromQuery] DateOnly? dateFrom = null,
            [FromQuery] DateOnly? dateTo = null)
        {
            var count = await mediator.Send(new GetPermanentPostingMORecordCount(search, dateFrom, dateTo));
            return Ok(new { count });
        }

        [HttpGet]
        public async Task<IActionResult> GetCombinedReportPaginated(
            [FromQuery] int page_no = 1,
            [FromQuery] byte row_per_page = 10,
            [FromQuery] string search = null,
            [FromQuery] DateOnly? dateFrom = null,
            [FromQuery] DateOnly? dateTo = null,
            [FromQuery] bool? entryStatus = null,
            [FromQuery] int? rabUnitId = null)
        {
            var pg = new Pagination { page_no = page_no, row_per_page = row_per_page };
            var (items, totalCount) = await mediator.Send(
                new GetPermanentPostingCombinedReportPaginated(pg, search, dateFrom, dateTo, entryStatus, rabUnitId)
                    with { CurrentUserId = GetCurrentUserId() });
            var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)row_per_page);
            return Ok(new { datalist = items, pages = new { Rows = totalCount, TotalPages = totalPages } });
        }

        [HttpGet]
        public async Task<IActionResult> GetPostedOutServedReportPaginated(
            [FromQuery] int page_no = 1,
            [FromQuery] byte row_per_page = 10,
            [FromQuery] string search = null,
            [FromQuery] DateOnly? dateFrom = null,
            [FromQuery] DateOnly? dateTo = null,
            [FromQuery] int? rankId = null,
            [FromQuery] int? presentUnitId = null)
        {
            var pg = new Pagination { page_no = page_no, row_per_page = row_per_page };
            var (items, totalCount) = await mediator.Send(
                new GetPostedOutServedReportPaginated(pg, search, dateFrom, dateTo, rankId, presentUnitId));
            var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)row_per_page);
            return Ok(new { datalist = items, pages = new { Rows = totalCount, TotalPages = totalPages } });
        }

        [HttpGet("{id}")]
        public async Task<IQueryable<PermanentPostingMORecord>> GetFilteredByKeysAsyn(int id)
            => await mediator.Send(new GetPermanentPostingMORecordOnKeys(id));

        [HttpGet("{id}")]
        public async Task<IQueryable<PermanentPostingMORecord>> GetOnConditionAsyn(int id)
            => await mediator.Send(new GetPermanentPostingMORecordOnCondition(x => x.Id == id));

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] PermanentPostingMORecord model)
        {
            ResultViewModel res = new();
            try { res = await mediator.Send(new InsertPermanentPostingMORecord(model)); HttpContext.Response.StatusCode = res.StatusCode; }
            catch (Exception) { throw; }
            return res;
        }

        [HttpPost]
        public async Task<ResultViewModel> UpdateAsyn([FromBody] PermanentPostingMORecord model)
        {
            ResultViewModel res = new();
            try { res = await mediator.Send(new UpdatePermanentPostingMORecord(model)); HttpContext.Response.StatusCode = res.StatusCode; }
            catch (Exception) { throw; }
            return res;
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] PermanentPostingMORecord model)
        {
            ResultViewModel res = new();
            try { res = await mediator.Send(new SaveUpdatePermanentPostingMORecord(x => x.Id == model.Id, model)); HttpContext.Response.StatusCode = res.StatusCode; }
            catch (Exception) { throw; }
            return res;
        }

        [HttpDelete("{id}")]
        public async Task<ResultViewModel> DeleteAsyn(int id)
        {
            ResultViewModel res = new();
            try { res = await mediator.Send(new DeletePermanentPostingMORecord(id)); HttpContext.Response.StatusCode = res.StatusCode; }
            catch (Exception) { throw; }
            return res;
        }
    }
}
