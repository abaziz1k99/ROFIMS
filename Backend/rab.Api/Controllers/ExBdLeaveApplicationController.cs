using System;
using System.Collections.Generic;
using rab.Models;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Commands.ExBdLeaveApplication;
using Queries.ExBdLeaveApplication;
using ViewModels;
using Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class ExBdLeaveApplicationController : ControllerBase
    {
        private readonly IMediator mediator;
        public ExBdLeaveApplicationController(IMediator _mediator)
        {
            mediator = _mediator;
        }

        [HttpGet]
        public async Task<IQueryable<ExBdLeaveApplication>> GetAll()
            => await mediator.Send(new GetAllExBdLeaveApplication());

        [HttpGet("{ExBdLeaveApplicationId}")]
        public async Task<IQueryable<ExBdLeaveApplication>> GetById(int ExBdLeaveApplicationId)
            => await mediator.Send(new GetExBdLeaveApplicationOnKeys(ExBdLeaveApplicationId));

        [HttpGet("{employeeId}")]
        public async Task<IQueryable<ExBdLeaveApplication>> GetByApplicant(int employeeId)
            => await mediator.Send(new GetExBdLeaveApplicationOnCondition(x => x.ApplicantEmployeeId == employeeId));

        [HttpGet("{noteSheetId}")]
        public async Task<IQueryable<ExBdLeaveApplication>> GetByNoteSheetId(int noteSheetId)
            => await mediator.Send(new GetExBdLeaveApplicationOnCondition(x => x.NoteSheetId == noteSheetId));

        /// <summary>
        /// Filter by application status: ApplicationReceived | NoteSheetInProcess | NoteSheetApproved | ClearanceGiven
        /// Leave empty to get all.
        /// </summary>
        [HttpGet]
        public async Task<IQueryable<ExBdLeaveApplication>> GetByStatus([FromQuery] string applicationStatus)
            => await mediator.Send(new GetExBdLeaveApplicationByStatus(applicationStatus));

        /// <summary>
        /// Progress view for a specific employee — shows application + notesheet + office order status.
        /// </summary>
        [HttpGet("{employeeId}")]
        public async Task<List<ExBdLeaveApplicationProgress>> GetProgressByEmployee(int employeeId)
            => await mediator.Send(new GetExBdLeaveApplicationProgress(employeeId));

        /// <summary>
        /// Returns bilingual body-text data (employee, placement hierarchy, countries, family) for notesheet generation.
        /// </summary>
        [HttpGet("{exBdLeaveApplicationId}")]
        public async Task<ExBdLeaveNoteSheetBodyData> GetNoteSheetBodyData(int exBdLeaveApplicationId)
            => await mediator.Send(new GetExBdLeaveNoteSheetBodyData(exBdLeaveApplicationId));

        /// <summary>
        /// List view with applicant info resolved.
        /// Filter by ApplicationDate range (optional), noteSheetStatus: NotGenerated | Generated | null (all).
        /// </summary>
        [HttpGet]
        public async Task<List<ExBdLeaveApplicationListView>> GetListView([FromQuery] string fromDate = null, [FromQuery] string toDate = null, [FromQuery] string noteSheetStatus = null)
        {
            DateOnly? from = string.IsNullOrEmpty(fromDate) ? null : DateOnly.Parse(fromDate);
            DateOnly? to = string.IsNullOrEmpty(toDate) ? null : DateOnly.Parse(toDate);
            return await mediator.Send(new GetExBdLeaveApplicationListView(from, to, noteSheetStatus) { CurrentUserId = GetCurrentUserId() });
        }

        [HttpGet("{employeeId}")]
        public async Task<ResultViewModel> CheckEligibility(int employeeId, [FromQuery] string fromDate = null, [FromQuery] string toDate = null, [FromQuery] int? excludeId = null)
        {
            ResultViewModel responses;
            try
            {
                DateOnly? from = string.IsNullOrEmpty(fromDate) ? null : DateOnly.Parse(fromDate);
                DateOnly? to = string.IsNullOrEmpty(toDate) ? null : DateOnly.Parse(toDate);
                responses = await mediator.Send(new CheckExBdLeaveEligibility(employeeId, from, to, excludeId));
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception) { throw; }
            return responses;
        }

        // ── Leave Avail ────────────────────────────────────────────────────────

        [HttpPost]
        public async Task<ResultViewModel> AvailLeave([FromBody] AvailExBdLeaveRequest request)
        {
            ResultViewModel responses;
            try
            {
                DateOnly? startDate = string.IsNullOrEmpty(request.AvailStartDate) ? null : DateOnly.Parse(request.AvailStartDate);
                DateOnly? endDate = string.IsNullOrEmpty(request.AvailEndDate) ? null : DateOnly.Parse(request.AvailEndDate);
                responses = await mediator.Send(new AvailExBdLeave(
                    request.ExBdLeaveApplicationId,
                    request.AvailStatus,
                    startDate,
                    endDate,
                    request.Remarks,
                    request.CurrentUser
                ));
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception) { throw; }
            return responses;
        }

        // ── CRUD ─────────────────────────────────────────────────────────────

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] ExBdLeaveApplication model)
        {
            ResultViewModel responses;
            try
            {
                responses = await mediator.Send(new InsertExBdLeaveApplication(model));
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception) { throw; }
            return responses;
        }

        [HttpPost]
        public async Task<ResultViewModel> UpdateAsyn([FromBody] ExBdLeaveApplication model)
        {
            ResultViewModel responses;
            try
            {
                responses = await mediator.Send(new UpdateExBdLeaveApplication(model));
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception) { throw; }
            return responses;
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] ExBdLeaveApplication model)
        {
            ResultViewModel responses;
            try
            {
                responses = await mediator.Send(new SaveUpdateExBdLeaveApplication(x => x.ExBdLeaveApplicationId == model.ExBdLeaveApplicationId, model));
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception) { throw; }
            return responses;
        }

        [HttpDelete("{ExBdLeaveApplicationId}")]
        public async Task<ResultViewModel> DeleteAsyn(int ExBdLeaveApplicationId)
        {
            ResultViewModel responses;
            try
            {
                responses = await mediator.Send(new DeleteExBdLeaveApplication(ExBdLeaveApplicationId));
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception) { throw; }
            return responses;
        }

        private string GetCurrentUserId()
        {
            return User?.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/userdata")?.Value
                ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User?.FindFirst("sub")?.Value
                ?? User?.FindFirst("Id")?.Value;
        }
    }
}
