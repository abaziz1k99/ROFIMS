using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Queries.DynamicSearch;
using ViewModels;

namespace Controllers;

[Authorize(AuthenticationSchemes = "Bearer")]
[Route("rab/api/[controller]/[action]")]
[ApiController]
    public class DynamicSearchController : ControllerBase
{
    private readonly IMediator _mediator;

    public DynamicSearchController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Mirrors the user-id extraction used across controllers
    /// (CourseInfoController, LeaveApplicationController, etc.). The
    /// "userdata" claim is the legacy WS-Identity URI; ClaimTypes.NameIdentifier
    /// is the standard fallback; "sub" and "Id" cover JWT variants.
    /// </summary>
    private string GetCurrentUserId()
    {
        return User?.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/userdata")?.Value
            ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? User?.FindFirst("sub")?.Value
            ?? User?.FindFirst("Id")?.Value;
    }

    /// <summary>
    /// Returns searchable field definitions with dropdown options for the given category.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<SearchFieldDefinition>>> GetSearchFields([FromQuery] string category)
    {
        var parsed = string.Equals(category, "OfficeManagement", StringComparison.OrdinalIgnoreCase)
            ? SearchCategory.OfficeManagement
            : SearchCategory.Employee;
        var fields = await _mediator.Send(new GetDynamicSearchFields(parsed));
        return Ok(fields);
    }

    /// <summary>
    /// Executes a dynamic search based on selected category and criteria.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<object>> Search([FromBody] DynamicSearchRequest request)
    {
        if (request?.Pagination == null)
            return BadRequest("Pagination is required.");

        if (request.GetCategory() == SearchCategory.Employee)
        {
            var (items, totalCount, orgScopeRestricted) =
                await _mediator.Send(new DynamicSearchEmployees(request, GetCurrentUserId()));
            var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)request.Pagination.row_per_page);
            // accessibleScope mirrors the wrapper /employee-reports endpoints
            // emit — the FE reads `orgScopeRestricted` to lock the Member
            // Status dropdown to "Servings" for unit-scoped users.
            return Ok(new
            {
                datalist = items,
                pages = new { Rows = totalCount, TotalPages = totalPages },
                accessibleScope = new { orgScopeRestricted }
            });
        }
        else
        {
            var (items, totalCount) = await _mediator.Send(new DynamicSearchOffice(request));
            var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)request.Pagination.row_per_page);
            return Ok(new { datalist = items, pages = new { Rows = totalCount, TotalPages = totalPages } });
        }
    }
}
