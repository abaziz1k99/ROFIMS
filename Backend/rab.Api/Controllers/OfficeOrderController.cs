using System.Collections.Generic;
using System.Threading.Tasks;
using Commands.OfficeOrder;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Queries.OfficeOrder;
using Queries.IdentityUserMapping;
using rab.Api.Extensions;
using ViewModels;

namespace Controllers;

[Authorize(AuthenticationSchemes = "Bearer")]
[Route("rab/api/[controller]/[action]")]
[ApiController]
public class OfficeOrderController : ControllerBase
{
    private readonly IMediator _mediator;

    public OfficeOrderController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Create a new Office Order from an approved General NoteSheet.</summary>
    [HttpPost]
    public async Task<ResultViewModel> CreateOfficeOrder([FromBody] CreateOfficeOrderRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>Update an existing Office Order (blocked if already approved).</summary>
    [HttpPost]
    public async Task<ResultViewModel> UpdateOfficeOrder([FromBody] UpdateOfficeOrderRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>Approve an Office Order with an optional note.</summary>
    [HttpPost]
    public async Task<ResultViewModel> ApproveOfficeOrder([FromBody] ApproveOfficeOrderRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>Show or hide the members table in an Office Order (blocked if already approved).</summary>
    [HttpPost]
    public async Task<ResultViewModel> SetShowMembersTable([FromBody] SetOfficeOrderShowMembersTableRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>Cancel an Office Order with a reason.</summary>
    [HttpPost]
    public async Task<ResultViewModel> CancelOfficeOrder([FromBody] CancelOfficeOrderRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>List all Office Order masters.</summary>
    [HttpGet]
    public async Task<ActionResult<List<GeneralNotesheetOfficeOrderDto>>> GetOfficeOrderMasters()
    {
        var list = await _mediator.Send(new GetOfficeOrderMastersRequest { CurrentUserId = User.GetCurrentUserId() });
        return Ok(list);
    }

    /// <summary>Office orders expanded to one row per member (access-scoped like the order list), server-side paged.</summary>
    [HttpPost]
    public async Task<ActionResult<object>> GetOfficeOrderMemberRowsPaginated([FromBody] GetOfficeOrderMemberRowsRequest request)
    {
        var req = (request ?? new GetOfficeOrderMemberRowsRequest()) with { CurrentUserId = User.GetCurrentUserId() };
        var result = await _mediator.Send(req);
        var pg = req.Pagination ?? new Pagination();
        var size = pg.row_per_page < 1 ? 20 : pg.row_per_page;
        var totalPages = result.Total == 0 ? 0 : (result.Total + size - 1) / size;
        return Ok(new
        {
            datalist = result.Items,
            pages = new { Rows = result.Total, TotalPages = totalPages },
            options = req.IncludeOptions
                ? new { letterNos = result.LetterNos, noteSheetNos = result.NoteSheetNos, motherOrganizations = result.MotherOrganizations }
                : null
        });
    }

    /// <summary>Get single Office Order by id with full details.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GeneralNotesheetOfficeOrderWithDetailsDto>> GetOfficeOrderById(int id)
    {
        var order = await _mediator.Send(new GetOfficeOrderByIdRequest(id));
        if (order == null) return NotFound();
        return Ok(order);
    }

    /// <summary>Members of an Office Order generated without a note sheet.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<List<OfficeOrderMemberDto>>> GetOfficeOrderMembers(int id)
    {
        var list = await _mediator.Send(new GetOfficeOrderMembersRequest(id));
        return Ok(list);
    }

    /// <summary>A member's "Formal / Clearance is given (subject)" remark, for the member profile.</summary>
    [HttpGet("{employeeId:int}")]
    public async Task<ActionResult<MemberOfficeOrderRemarkDto>> GetMemberOfficeOrderRemark(int employeeId)
    {
        return Ok(await _mediator.Send(new GetMemberOfficeOrderRemarkRequest(employeeId)));
    }

    /// <summary>
    /// Get approved General NoteSheets that don't yet have a generated Office Order.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<ApprovedNoteSheetForPostingOrderDto>>> GetApprovedGeneralNoteSheetsForOfficeOrder()
    {
        var list = await _mediator.Send(new GetApprovedGeneralNoteSheetsForOfficeOrderRequest());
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
