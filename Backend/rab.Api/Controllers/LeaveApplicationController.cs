using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using rab.Models;
using Commands.LeaveApplication;
using Queries.LeaveApplication;
using ViewModels;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class LeaveApplicationController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LeaveApplicationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _mediator.Send(new GetAllLeaveApplication());
            var list = data?.ToList() ?? Enumerable.Empty<LeaveApplication>().ToList();
            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _mediator.Send(new GetLeaveApplicationOnKeys(id));
            var item = data?.FirstOrDefault();
            if (item == null)
                return NotFound();
            return Ok(item);
        }

        [HttpGet]
        public async Task<IActionResult> GetByStatus([FromQuery] int? leaveApplicationStatusId)
        {
            var data = await _mediator.Send(new GetLeaveApplicationByStatus(leaveApplicationStatusId));
            var list = data?.ToList() ?? Enumerable.Empty<LeaveApplication>().ToList();
            return Ok(list);
        }

        /// <summary>Get applications by status, filtered to those visible to current user (applicant, appliedBy, or finalApprover).</summary>
        [HttpGet]
        public async Task<IActionResult> GetByStatusForUser([FromQuery] int? leaveApplicationStatusId, [FromQuery] int currentUserEmployeeId)
        {
            var data = await _mediator.Send(new GetLeaveApplicationByStatusForUser(leaveApplicationStatusId, currentUserEmployeeId));
            var list = data?.ToList() ?? Enumerable.Empty<LeaveApplication>().ToList();
            return Ok(list);
        }

        /// <summary>Get applications by status and type with server-side pagination. typeFilter: myApplication, applyForOther, actionTakenByMe, actionRequiredByMe. Optional filter: rabId, serviceId, leaveTypeId, fromDate, toDate.</summary>
        [HttpGet]
        public async Task<IActionResult> GetByStatusForUserPaginated(
            [FromQuery] int? leaveApplicationStatusId,
            [FromQuery] int currentUserEmployeeId,
            [FromQuery] string typeFilter,
            [FromQuery] string rabId = null,
            [FromQuery] string serviceId = null,
            [FromQuery] int? leaveTypeId = null,
            [FromQuery] System.DateOnly? fromDate = null,
            [FromQuery] System.DateOnly? toDate = null,
            [FromQuery] int page_no = 1,
            [FromQuery] byte row_per_page = 10,
            [FromQuery] int[] additionalStatusIds = null,
            [FromQuery] string myDecisionFilter = null,
            [FromQuery] bool includeReturned = false,
            [FromQuery] bool onlyReturned = false)
        {
            ViewModels.LeaveApplicationFilterRequest filter = null;
            if (!string.IsNullOrWhiteSpace(rabId) || !string.IsNullOrWhiteSpace(serviceId) || (leaveTypeId.HasValue && leaveTypeId.Value > 0) || fromDate.HasValue || toDate.HasValue)
            {
                filter = new ViewModels.LeaveApplicationFilterRequest
                {
                    RabId = rabId?.Trim(),
                    ServiceId = serviceId?.Trim(),
                    LeaveTypeId = leaveTypeId,
                    FromDate = fromDate,
                    ToDate = toDate
                };
            }
            var pg = new ViewModels.Pagination { page_no = page_no, row_per_page = row_per_page };
            var (items, totalCount) = await _mediator.Send(new GetLeaveApplicationByStatusForUserPaginated(
                leaveApplicationStatusId, currentUserEmployeeId, typeFilter ?? "myApplication", filter, pg, additionalStatusIds, myDecisionFilter, includeReturned, onlyReturned));
            var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)row_per_page);
            return Ok(new { datalist = items, pages = new { Rows = totalCount, TotalPages = totalPages } });
        }

        /// <summary>Admin-style "full history" — returns every leave application (no user-visibility narrowing) with full recommender chain attached. Optional filters: rabId, serviceId, leaveTypeId, fromDate, toDate, statusIds.</summary>
        [HttpGet]
        public async Task<IActionResult> GetAllPaginated(
            [FromQuery] int page_no = 1,
            [FromQuery] byte row_per_page = 10,
            [FromQuery] string rabId = null,
            [FromQuery] string serviceId = null,
            [FromQuery] int? leaveTypeId = null,
            [FromQuery] System.DateOnly? fromDate = null,
            [FromQuery] System.DateOnly? toDate = null,
            [FromQuery] int[] statusIds = null)
        {
            ViewModels.LeaveApplicationFilterRequest filter = null;
            if (!string.IsNullOrWhiteSpace(rabId) || !string.IsNullOrWhiteSpace(serviceId) || (leaveTypeId.HasValue && leaveTypeId.Value > 0) || fromDate.HasValue || toDate.HasValue)
            {
                filter = new ViewModels.LeaveApplicationFilterRequest
                {
                    RabId = rabId?.Trim(),
                    ServiceId = serviceId?.Trim(),
                    LeaveTypeId = leaveTypeId,
                    FromDate = fromDate,
                    ToDate = toDate
                };
            }
            var pg = new ViewModels.Pagination { page_no = page_no, row_per_page = row_per_page };
            // CurrentUserId from the JWT enables org-tree + member-type access scoping
            // server-side. The handler treats null as "no scope filter" for legacy callers.
            var req = new GetAllLeaveApplicationPaginated(statusIds ?? System.Array.Empty<int>(), filter, pg)
                with { CurrentUserId = GetCurrentUserId() };
            var (items, totalCount) = await _mediator.Send(req);
            var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)row_per_page);
            return Ok(new { datalist = items, pages = new { Rows = totalCount, TotalPages = totalPages } });
        }

        private string? GetCurrentUserId()
        {
            return User?.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/userdata")?.Value
                ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User?.FindFirst("sub")?.Value
                ?? User?.FindFirst("Id")?.Value;
        }

        [HttpGet("ByApplicant/{applicantEmployeeId:int}")]
        public async Task<IActionResult> GetByApplicant(int applicantEmployeeId)
        {
            var data = await _mediator.Send(new GetLeaveApplicationByApplicant(applicantEmployeeId));
            var list = data?.ToList() ?? Enumerable.Empty<LeaveApplication>().ToList();
            return Ok(list);
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] LeaveApplication model)
        {
            try
            {
                var result = await _mediator.Send(new InsertLeaveApplication(model));
                Response.StatusCode = result.StatusCode;
                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<ResultViewModel> UpdateAsyn([FromBody] LeaveApplication model)
        {
            try
            {
                var result = await _mediator.Send(new UpdateLeaveApplication(model));
                Response.StatusCode = result.StatusCode;
                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<ResultViewModel> SubmitForApproval([FromBody] SubmitForApprovalRequest request)
        {
            if (request?.LeaveApplicationId == 0)
                return new ResultViewModel { StatusCode = 400, Description = "Invalid LeaveApplicationId." };
            var result = await _mediator.Send(new SubmitForApprovalLeaveApplication(request.LeaveApplicationId));
            Response.StatusCode = result.StatusCode;
            return result;
        }

        [HttpPost]
        public async Task<ResultViewModel> Approve([FromBody] ApproveDeclineRequest request)
        {
            if (request?.LeaveApplicationId == 0)
                return new ResultViewModel { StatusCode = 400, Description = "Invalid request." };
            var result = await _mediator.Send(new ApproveLeaveApplication(request.LeaveApplicationId, request.EmployeeId, request.Remark ?? ""));
            Response.StatusCode = result.StatusCode;
            return result;
        }

        [HttpPost]
        public async Task<ResultViewModel> Decline([FromBody] ApproveDeclineRequest request)
        {
            if (request?.LeaveApplicationId == 0)
                return new ResultViewModel { StatusCode = 400, Description = "Invalid request." };
            var result = await _mediator.Send(new DeclineLeaveApplication(request.LeaveApplicationId, request.EmployeeId, request.Remark ?? ""));
            Response.StatusCode = result.StatusCode;
            return result;
        }

        /// <summary>
        /// Returns a Pending application back to the applicant for corrections. Reuses the
        /// ApproveDeclineRequest DTO — Remark carries the (required) return reason.
        /// </summary>
        [HttpPost]
        public async Task<ResultViewModel> Return([FromBody] ApproveDeclineRequest request)
        {
            if (request?.LeaveApplicationId == 0)
                return new ResultViewModel { StatusCode = 400, Description = "Invalid request." };
            var result = await _mediator.Send(new ReturnLeaveApplication(request.LeaveApplicationId, request.EmployeeId, request.Remark ?? ""));
            Response.StatusCode = result.StatusCode;
            return result;
        }

        [HttpDelete("{leaveApplicationId}")]
        public async Task<ResultViewModel> DeleteAsyn(int leaveApplicationId)
        {
            try
            {
                var result = await _mediator.Send(new DeleteLeaveApplication(leaveApplicationId));
                Response.StatusCode = result.StatusCode;
                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public class SubmitForApprovalRequest
        {
            public int LeaveApplicationId { get; set; }
        }

        public class ApproveDeclineRequest
        {
            public int LeaveApplicationId { get; set; }
            public int EmployeeId { get; set; }
            public string Remark { get; set; }
        }
    }
}
