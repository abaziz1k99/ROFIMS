using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Commands.NoteSheetSubject;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Queries.NoteSheetSubject;
using ViewModels;

namespace Controllers;

[Authorize(AuthenticationSchemes = "Bearer")]
[Route("rab/api/[controller]/[action]")]
[ApiController]
public class NoteSheetSubjectController : ControllerBase
{
    private readonly IMediator _mediator;

    public NoteSheetSubjectController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Paged grid for the basic-setup screen. noteSheetType empty = all 3 types.</summary>
    [HttpGet]
    public async Task<IActionResult> GetPaginated([FromQuery] string noteSheetType, [FromQuery] string searchValue, [FromQuery] Pagination pg)
    {
        var result = await _mediator.Send(
            new GetNoteSheetSubjectsPagedRequest(noteSheetType, searchValue, pg.page_no, pg.row_per_page));

        var size = pg.row_per_page < 1 ? 20 : pg.row_per_page;
        var pages = new Pages
        {
            Rows = result.Total,
            TotalPages = (int)Math.Ceiling(result.Total / (double)size)
        };
        return Ok(new { datalist = result.Items, pages });
    }

    /// <summary>Active subjects for a given note-sheet type (consumer dropdowns).</summary>
    [HttpGet("{noteSheetType}")]
    public async Task<IActionResult> GetActiveByType(string noteSheetType)
    {
        var list = await _mediator.Send(new GetActiveNoteSheetSubjectsByTypeRequest(noteSheetType));
        return Ok(list);
    }

    [HttpPost]
    public async Task<ResultViewModel> Save([FromBody] CreateNoteSheetSubjectRequest request)
        => await _mediator.Send(request with { CreatedBy = GetCurrentUserId() });

    [HttpPut]
    public async Task<ResultViewModel> Update([FromBody] UpdateNoteSheetSubjectRequest request)
        => await _mediator.Send(request with { LastUpdatedBy = GetCurrentUserId() });

    [HttpDelete("{id:int}")]
    public async Task<ResultViewModel> Delete(int id)
        => await _mediator.Send(new DeleteNoteSheetSubjectRequest(id, GetCurrentUserId()));

    private string GetCurrentUserId()
    {
        return User?.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/userdata")?.Value
            ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? User?.FindFirst("sub")?.Value
            ?? User?.FindFirst("Id")?.Value;
    }
}
