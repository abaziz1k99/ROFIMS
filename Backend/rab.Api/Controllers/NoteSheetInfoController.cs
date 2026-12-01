using System;
using System.Collections.Generic;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.NoteSheetInfo;
using Queries.NoteSheetInfo;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class NoteSheetInfoController : ControllerBase
    {
        private readonly IMediator mediator;
        private readonly rab.Api.Services.ICurrentUser currentUser;
        private readonly Interfaces.IIdentityUserMappingQuery mappingQuery;

        public NoteSheetInfoController(IMediator _mediator, rab.Api.Services.ICurrentUser _currentUser, Interfaces.IIdentityUserMappingQuery _mappingQuery)
        {
            mediator = _mediator;
            currentUser = _currentUser;
            mappingQuery = _mappingQuery;
        }

        [HttpGet]
        public async Task<IQueryable<NoteSheetInfo>> GetAll()
            => await mediator.Send(new GetAllNoteSheetInfo());

        [HttpGet("{NoteSheetId}")]
        public async Task<IQueryable<NoteSheetInfo>> GetFilteredByKeysAsyn(int NoteSheetId)
        {
            if (!await CanViewAsync(NoteSheetId))
                return new List<NoteSheetInfo>().AsQueryable();
            return await mediator.Send(new GetNoteSheetInfoOnKeys(NoteSheetId));
        }

        [HttpGet("{NoteSheetId}")]
        public async Task<IQueryable<NoteSheetInfo>> GetOnConditionAsyn(int NoteSheetId)
        {
            if (!await CanViewAsync(NoteSheetId))
                return new List<NoteSheetInfo>().AsQueryable();
            return await mediator.Send(new GetNoteSheetInfoOnCondition(x => x.NoteSheetId == NoteSheetId));
        }

        [HttpGet("{NoteSheetId}")]
        public async Task<NoteSheetExBdLeavePreview> GetExBdLeavePreview(int NoteSheetId)
        {
            if (!await CanViewAsync(NoteSheetId))
                return null;
            return await mediator.Send(new GetNoteSheetExBdLeavePreview(NoteSheetId));
        }

        /// <summary>
        /// Filter by workflow status: draft | initiator | recommender | final_approval | cancel
        /// Leave empty to get all.
        /// </summary>
        [HttpGet]
        public async Task<IQueryable<NoteSheetInfo>> GetByStatus([FromQuery] string currentStatus, [FromQuery] string noteSheetType = null)
            => await mediator.Send(new GetNoteSheetInfoByStatus(currentStatus) { NoteSheetType = noteSheetType, CurrentUserId = currentUser.UserId });

        /// <summary>
        /// System-generate note sheets currently waiting on the logged-in user as the current
        /// approver (initiator / recommender / final approver), optionally filtered by type.
        /// </summary>
        [HttpGet]
        public async Task<IQueryable<NoteSheetInfo>> GetMyPending([FromQuery] string noteSheetType)
        {
            var employeeId = await mappingQuery.GetEmployeeIdByUserIdAsync(currentUser.UserId);
            if (employeeId is not > 0)
                return new List<NoteSheetInfo>().AsQueryable();
            return await mediator.Send(new GetNoteSheetMyPending(employeeId.Value, noteSheetType));
        }

        // ── Workflow actions ──────────────────────────────────────────────────

        [HttpPost]
        public async Task<ResultViewModel> SubmitForApproval([FromBody] SubmitForApprovalRequest request)
        {
            if (request?.NoteSheetId == 0)
                return new ResultViewModel { StatusCode = 400, Description = "Invalid NoteSheetId." };
            return await mediator.Send(new SubmitForApprovalNoteSheetInfo(request.NoteSheetId, request.LastUpdatedBy));
        }

        /// <summary>Approve at the current step (initiator / recommender / final_approval).</summary>
        [HttpPost]
        public async Task<ResultViewModel> Approve([FromBody] ApproveDeclineBackRequest request)
        {
            if (request?.NoteSheetId == 0)
                return new ResultViewModel { StatusCode = 400, Description = "Invalid request." };
            return await mediator.Send(new ApproveNoteSheetInfo(request.NoteSheetId, request.EmployeeId, request.Remark ?? "", request.LastUpdatedBy));
        }

        /// <summary>Cancel at the current step.</summary>
        [HttpPost]
        public async Task<ResultViewModel> Decline([FromBody] ApproveDeclineBackRequest request)
        {
            if (request?.NoteSheetId == 0)
                return new ResultViewModel { StatusCode = 400, Description = "Invalid request." };
            return await mediator.Send(new DeclineNoteSheetInfo(request.NoteSheetId, request.EmployeeId, request.Remark ?? "", request.LastUpdatedBy));
        }

        /// <summary>Send back one step for revision.</summary>
        [HttpPost]
        public async Task<ResultViewModel> Back([FromBody] ApproveDeclineBackRequest request)
        {
            if (request?.NoteSheetId == 0)
                return new ResultViewModel { StatusCode = 400, Description = "Invalid request." };
            return await mediator.Send(new BackNoteSheetInfo(request.NoteSheetId, request.EmployeeId, request.Remark ?? "", request.LastUpdatedBy));
        }

        /// <summary>Get the full back history for a note sheet, newest first.</summary>
        [HttpGet]
        public async Task<IEnumerable<rab.Models.NoteSheetBackHistory>> GetBackHistory([FromQuery] int noteSheetId)
        {
            if (!await CanViewAsync(noteSheetId))
                return new List<rab.Models.NoteSheetBackHistory>();
            return await mediator.Send(new Queries.NoteSheetInfo.GetNoteSheetBackHistory(noteSheetId));
        }

        /// <summary>
        /// Resource-level authorization: may the JWT user view this note-sheet? Mirrors the
        /// list scope so a note-sheet hidden from a user in the list can't be opened directly
        /// by editing the id in the URL / calling the API (IDOR guard). Fail-closed.
        /// </summary>
        private Task<bool> CanViewAsync(int noteSheetId)
            => mediator.Send(new CheckNoteSheetAccess(noteSheetId) { CurrentUserId = currentUser.UserId });

        /// <summary>Search distinct subjects for autocomplete suggestions.</summary>
        [HttpGet]
        public async Task<IEnumerable<string>> SearchSubjects([FromQuery] string query)
            => await mediator.Send(new SearchNoteSheetSubjects(query ?? ""));

        // ── CRUD ─────────────────────────────────────────────────────────────

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] NoteSheetInfo model)
        {
            ResultViewModel responses;
            try
            {
                responses = await mediator.Send(new InsertNoteSheetInfo(model));
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception) { throw; }
            return responses;
        }

        [HttpPost]
        public async Task<ResultViewModel> UpdateAsyn([FromBody] NoteSheetInfo model)
        {
            ResultViewModel responses;
            try
            {
                responses = await mediator.Send(new UpdateNoteSheetInfo(model));
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception) { throw; }
            return responses;
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] NoteSheetInfo model)
        {
            ResultViewModel responses;
            try
            {
                responses = await mediator.Send(new SaveUpdateNoteSheetInfo(x => x.NoteSheetId == model.NoteSheetId, model));
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception) { throw; }
            return responses;
        }

        [HttpDelete("{NoteSheetId}")]
        public async Task<ResultViewModel> DeleteAsyn(int NoteSheetId)
        {
            ResultViewModel responses;
            try
            {
                responses = await mediator.Send(new DeleteNoteSheetInfo(NoteSheetId));
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception) { throw; }
            return responses;
        }
    }

}
