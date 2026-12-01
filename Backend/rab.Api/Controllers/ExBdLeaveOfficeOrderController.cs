using System.Collections.Generic;
using System.Threading.Tasks;
using Commands.ExBdLeaveOfficeOrder;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Queries.ExBdLeaveOfficeOrder;
using Queries.IdentityUserMapping;
using ViewModels;

namespace Controllers;

[Authorize(AuthenticationSchemes = "Bearer")]
[Route("rab/api/[controller]/[action]")]
[ApiController]
public class ExBdLeaveOfficeOrderController : ControllerBase
{
    private readonly IMediator _mediator;

    public ExBdLeaveOfficeOrderController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Create a new Office Order from an approved Ex-BD Leave NoteSheet.</summary>
    [HttpPost]
    public async Task<ResultViewModel> CreateOfficeOrder([FromBody] CreateExBdLeaveOfficeOrderRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>Update an existing Office Order (blocked if already approved).</summary>
    [HttpPost]
    public async Task<ResultViewModel> UpdateOfficeOrder([FromBody] UpdateExBdLeaveOfficeOrderRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>Approve an Office Order with an optional note.</summary>
    [HttpPost]
    public async Task<ResultViewModel> ApproveOfficeOrder([FromBody] ApproveExBdLeaveOfficeOrderRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>Cancel an Office Order with a reason.</summary>
    [HttpPost]
    public async Task<ResultViewModel> CancelOfficeOrder([FromBody] CancelExBdLeaveOfficeOrderRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>List all Ex-BD Leave Office Order masters.</summary>
    [HttpGet]
    public async Task<ActionResult<List<ExBdLeaveOfficeOrderDto>>> GetOfficeOrderMasters()
    {
        var list = await _mediator.Send(new GetExBdLeaveOfficeOrderMastersRequest());
        return Ok(list);
    }

    /// <summary>Get single Office Order by id with full details.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ExBdLeaveOfficeOrderWithDetailsDto>> GetOfficeOrderById(int id)
    {
        var order = await _mediator.Send(new GetExBdLeaveOfficeOrderByIdRequest(id));
        if (order == null) return NotFound();
        return Ok(order);
    }

    /// <summary>
    /// Get approved Ex-BD Leave NoteSheets that don't yet have a generated Office Order.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<ApprovedNoteSheetForPostingOrderDto>>> GetApprovedExBdLeaveNoteSheetsForOfficeOrder()
    {
        var list = await _mediator.Send(new GetApprovedExBdLeaveNoteSheetsForOfficeOrderRequest());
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
