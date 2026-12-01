using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Commands.RftsCourseRef;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Queries.RftsCourseRef;
using ViewModels;

namespace Controllers;

/// <summary>
/// RFTS Course / Reference master — the lookup of Course No (Reference No) + Date
/// that the RFTS posting screens pick from.
/// </summary>
[Authorize(AuthenticationSchemes = "Bearer")]
[Route("rab/api/[controller]/[action]")]
[ApiController]
public class RftsCourseRefController : ControllerBase
{
    private readonly IMediator _mediator;

    public RftsCourseRefController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Paged grid for the RFTS Course / Reference screen.</summary>
    [HttpGet]
    public async Task<IActionResult> GetPaginated([FromQuery] string searchValue, [FromQuery] Pagination pg)
    {
        var result = await _mediator.Send(
            new GetRftsCourseRefsPagedRequest(searchValue, pg.page_no, pg.row_per_page));

        var size = pg.row_per_page < 1 ? 20 : pg.row_per_page;
        var pages = new Pages
        {
            Rows = result.Total,
            TotalPages = (int)Math.Ceiling(result.Total / (double)size)
        };
        return Ok(new { datalist = result.Items, pages });
    }

    /// <summary>Active course / reference rows for consumer dropdowns.</summary>
    [HttpGet]
    public async Task<IActionResult> GetActive()
    {
        var list = await _mediator.Send(new GetActiveRftsCourseRefsRequest());
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var dto = await _mediator.Send(new GetRftsCourseRefByIdRequest(id));
        if (dto == null) return NotFound();
        return Ok(dto);
    }

    /// <summary>Rows for the RFTS orientation-training nominal roll export (Print / Word / Excel).</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetReport(int id)
    {
        var dto = await _mediator.Send(new GetRftsCourseRefReportRequest(id));
        if (dto == null) return NotFound();
        return Ok(dto);
    }

    [HttpPost]
    public async Task<ResultViewModel> Save([FromBody] CreateRftsCourseRefRequest request)
        => await _mediator.Send(request with { CreatedBy = GetCurrentUserId() });

    [HttpPut]
    public async Task<ResultViewModel> Update([FromBody] UpdateRftsCourseRefRequest request)
        => await _mediator.Send(request with { LastUpdatedBy = GetCurrentUserId() });

    [HttpDelete("{id:int}")]
    public async Task<ResultViewModel> Delete(int id)
        => await _mediator.Send(new DeleteRftsCourseRefRequest(id, GetCurrentUserId()));

    /// <summary>Drop selected employees from a course without touching the header.</summary>
    [HttpPost]
    public async Task<ResultViewModel> RemoveMembers([FromBody] RemoveRftsCourseRefMembersRequest request)
        => await _mediator.Send(request);

    private string GetCurrentUserId()
    {
        return User?.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/userdata")?.Value
            ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? User?.FindFirst("sub")?.Value
            ?? User?.FindFirst("Id")?.Value;
    }
}
