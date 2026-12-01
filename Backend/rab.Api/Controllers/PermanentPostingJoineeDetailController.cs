using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Commands.PermanentPostingJoineeDetail;
using Queries.PermanentPostingJoineeDetail;
using rab.Models;
using ViewModels;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class PermanentPostingJoineeDetailController : ControllerBase
    {
        private readonly IMediator mediator;
        public PermanentPostingJoineeDetailController(IMediator _mediator) => mediator = _mediator;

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
        public async Task<IQueryable<PermanentPostingJoineeDetail>> GetAll()
            => await mediator.Send(new GetAllPermanentPostingJoineeDetail());

        [HttpGet]
        public async Task<List<PermanentPostingJoineeDetailListDto>> GetAllListAsyn()
            => await mediator.Send(new GetAllPermanentPostingJoineeDetailList { CurrentUserId = GetCurrentUserId() });

        [HttpPost]
        public async Task<ActionResult<object>> GetPaginatedFiltered([FromBody] PermanentPostingJoineeDetailPaginatedFilterRequest request)
        {
            if (request?.Pagination == null)
                return BadRequest("Pagination is required.");
            var mediatorReq = new GetPermanentPostingJoineeDetailPaginatedFiltered(
                request.Pagination,
                request.Filter ?? new PermanentPostingJoineeDetailFilterRequest());
            var (items, totalCount) = await mediator.Send(mediatorReq);
            var pg = request.Pagination;
            var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pg.row_per_page);
            return Ok(new { datalist = items, pages = new { Rows = totalCount, TotalPages = totalPages } });
        }

        [HttpPost]
        public async Task<ActionResult<object>> GetCountFiltered([FromBody] PermanentPostingJoineeDetailFilterRequest filter)
        {
            var count = await mediator.Send(new GetPermanentPostingJoineeDetailCountFiltered(
                filter ?? new PermanentPostingJoineeDetailFilterRequest()));
            return Ok(new { count });
        }

        [HttpGet("{id}")]
        public async Task<IQueryable<PermanentPostingJoineeDetail>> GetFilteredByKeysAsyn(int id)
            => await mediator.Send(new GetPermanentPostingJoineeDetailOnKeys(id));

        [HttpGet("{permanentPostingMORecordId}")]
        public async Task<IQueryable<PermanentPostingJoineeDetail>> GetByRecordIdAsyn(int permanentPostingMORecordId)
            => await mediator.Send(new GetPermanentPostingJoineeDetailOnCondition(x => x.PermanentPostingMORecordId == permanentPostingMORecordId));

        [HttpGet("{serviceId}")]
        public async Task<IQueryable<PermanentPostingJoineeDetail>> GetByServiceIdAsyn(string serviceId)
            => await mediator.Send(new GetPermanentPostingJoineeDetailOnCondition(x => x.ServiceId == serviceId));

        [HttpGet("{serviceId}")]
        public async Task<IQueryable<PermanentPostingJoineeDetail>> GetPendingByServiceIdAsyn(string serviceId)
            => await mediator.Send(new GetPermanentPostingJoineeDetailOnCondition(x => x.ServiceId == serviceId && !x.IsAddedInNewJoineeDataEntry));

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] PermanentPostingJoineeDetail model)
        {
            ResultViewModel res = new();
            try { res = await mediator.Send(new InsertPermanentPostingJoineeDetail(model)); HttpContext.Response.StatusCode = res.StatusCode; }
            catch (Exception) { throw; }
            return res;
        }

        [HttpPost]
        public async Task<ResultViewModel> UpdateAsyn([FromBody] PermanentPostingJoineeDetail model)
        {
            ResultViewModel res = new();
            try { res = await mediator.Send(new UpdatePermanentPostingJoineeDetail(model)); HttpContext.Response.StatusCode = res.StatusCode; }
            catch (Exception) { throw; }
            return res;
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] PermanentPostingJoineeDetail model)
        {
            ResultViewModel res = new();
            try { res = await mediator.Send(new SaveUpdatePermanentPostingJoineeDetail(x => x.Id == model.Id, model)); HttpContext.Response.StatusCode = res.StatusCode; }
            catch (Exception) { throw; }
            return res;
        }

        [HttpDelete("{id}")]
        public async Task<ResultViewModel> DeleteAsyn(int id)
        {
            ResultViewModel res = new();
            try { res = await mediator.Send(new DeletePermanentPostingJoineeDetail(id)); HttpContext.Response.StatusCode = res.StatusCode; }
            catch (Exception) { throw; }
            return res;
        }
    }
}
