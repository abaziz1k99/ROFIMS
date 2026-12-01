using System.Collections.Generic;
using System.Threading.Tasks;
using Commands.ExBdLeaveClearance;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Queries.ExBdLeaveClearance;
using Queries.IdentityUserMapping;
using ViewModels;

namespace Controllers;

[Authorize(AuthenticationSchemes = "Bearer")]
[Route("rab/api/[controller]/[action]")]
[ApiController]
public class ExBdLeaveClearanceController : ControllerBase
{
    private readonly IMediator _mediator;

    public ExBdLeaveClearanceController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Create a new Clearance from an approved Ex-BD Leave NoteSheet.</summary>
    [HttpPost]
    public async Task<ResultViewModel> CreateClearance([FromBody] CreateExBdLeaveClearanceRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>Update an existing Clearance (blocked if already approved).</summary>
    [HttpPost]
    public async Task<ResultViewModel> UpdateClearance([FromBody] UpdateExBdLeaveClearanceRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>Approve a Clearance with an optional note.</summary>
    [HttpPost]
    public async Task<ResultViewModel> ApproveClearance([FromBody] ApproveExBdLeaveClearanceRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>Cancel a Clearance with a reason.</summary>
    [HttpPost]
    public async Task<ResultViewModel> CancelClearance([FromBody] CancelExBdLeaveClearanceRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>List all Ex-BD Leave Clearance masters.</summary>
    [HttpGet]
    public async Task<ActionResult<List<ExBdLeaveClearanceDto>>> GetClearanceMasters()
    {
        var list = await _mediator.Send(new GetExBdLeaveClearanceMastersRequest());
        return Ok(list);
    }

    /// <summary>Get single Clearance by id with full details.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ExBdLeaveClearanceWithDetailsDto>> GetClearanceById(int id)
    {
        var order = await _mediator.Send(new GetExBdLeaveClearanceByIdRequest(id));
        if (order == null) return NotFound();
        return Ok(order);
    }

    /// <summary>
    /// Get approved Ex-BD Leave NoteSheets that don't yet have a generated Clearance.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<ApprovedNoteSheetForPostingOrderDto>>> GetApprovedExBdLeaveNoteSheetsForClearance()
    {
        var list = await _mediator.Send(new GetApprovedExBdLeaveNoteSheetsForClearanceRequest());
        return Ok(list);
    }

    /// <summary>Get mapped users (with employee ID) for approval person dropdown.</summary>
    [HttpGet]
    public async Task<ActionResult<List<ApprovalPersonDropdownDto>>> GetApprovalEmployees([FromQuery] string search = null)
    {
        var list = await _mediator.Send(new GetMappedEmployeesForDropdownQuery(search));
        return Ok(list);
    }
}
