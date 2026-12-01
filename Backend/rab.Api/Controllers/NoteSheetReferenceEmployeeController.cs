using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Commands.NoteSheetReferenceEmployee;
using Queries.NoteSheetReferenceEmployee;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using rab.Models;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class NoteSheetReferenceEmployeeController : ControllerBase
    {
        private readonly IMediator mediator;
        public NoteSheetReferenceEmployeeController(IMediator _mediator)
        {
            mediator = _mediator;
        }

        [HttpGet("{noteSheetId}")]
        public async Task<IQueryable<NoteSheetReferenceEmployee>> GetByNoteSheetId(int noteSheetId)
            => await mediator.Send(new GetNoteSheetReferenceEmployeesByNoteSheetId(noteSheetId));

        /// <summary>
        /// Clearance-subject support: for an employee, returns the posted-out record id and whether
        /// that posted-out member is already referenced in another note-sheet.
        /// </summary>
        [HttpGet]
        public async Task<PostedOutClearanceInfoDto> GetPostedOutClearanceInfo(int employeeId, int? excludeNoteSheetId = null)
            => await mediator.Send(new GetPostedOutClearanceInfo(employeeId, excludeNoteSheetId));

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] NoteSheetReferenceEmployee model)
        {
            ResultViewModel responses;
            try
            {
                responses = await mediator.Send(new InsertNoteSheetReferenceEmployee(model));
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception) { throw; }
            return responses;
        }

        [HttpDelete("{id}")]
        public async Task<ResultViewModel> DeleteAsyn(int id)
        {
            ResultViewModel responses;
            try
            {
                responses = await mediator.Send(new DeleteNoteSheetReferenceEmployee(id));
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception) { throw; }
            return responses;
        }

        /// <summary>
        /// Get approved General notesheets where the employee is a reference member, with Office Order info.
        /// </summary>
        [HttpGet("{employeeId}")]
        public async Task<List<EmployeeApprovedNoteSheetDto>> GetApprovedNoteSheetsByEmployeeId(int employeeId)
            => await mediator.Send(new GetApprovedNoteSheetsByEmployeeId(employeeId));

        /// <summary>
        /// Syncs the reference employee list for a notesheet. Removes old, inserts/updates with InformationJson.
        /// Body: { noteSheetId: int, employees: [{ employeeId, informationJson }], updatedBy: string }
        /// </summary>
        [HttpPost]
        public async Task<ResultViewModel> Sync([FromBody] SyncReferenceEmployeesRequest request)
        {
            ResultViewModel responses;
            try
            {
                responses = await mediator.Send(new SyncNoteSheetReferenceEmployees(
                    request.NoteSheetId,
                    request.Employees ?? new List<ReferenceEmployeeItem>(),
                    request.UpdatedBy ?? "system"
                ));
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception) { throw; }
            return responses;
        }

        /// <summary>
        /// Saves the members-table column set (labels, order, widths) for a notesheet without
        /// touching member values or the member list. Body: { noteSheetId, columnsJson, updatedBy }
        /// </summary>
        [HttpPost]
        public async Task<ResultViewModel> UpdateColumns([FromBody] UpdateReferenceEmployeeColumnsRequest request)
        {
            var responses = await mediator.Send(new UpdateNoteSheetReferenceEmployeeColumns(
                request.NoteSheetId,
                request.ColumnsJson,
                request.UpdatedBy ?? "system"
            ));
            HttpContext.Response.StatusCode = responses.StatusCode;
            return responses;
        }
    }

    public class UpdateReferenceEmployeeColumnsRequest
    {
        public int NoteSheetId { get; set; }
        /// <summary>The members-table column definitions (JSON array), stored into every member row.</summary>
        public string ColumnsJson { get; set; }
        public string UpdatedBy { get; set; }
    }

    public class SyncReferenceEmployeesRequest
    {
        public int NoteSheetId { get; set; }
        public List<ReferenceEmployeeItem> Employees { get; set; }
        public string UpdatedBy { get; set; }
    }
}
