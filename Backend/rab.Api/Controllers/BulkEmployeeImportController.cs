using System;
using System.IO;
using System.Security.Claims;
using System.Threading.Tasks;
using Commands.EmployeeImport;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Queries.EmployeeImport;
using ViewModels;

namespace Controllers
{
    /// <summary>
    /// Bulk employee onboarding via Excel: download a pre-filled template (with
    /// dropdowns) and upload a completed file to insert EmployeeInfo + one
    /// PreviousRABServiceInfo per row. Uniqueness is keyed on Service ID + RAB ID.
    /// </summary>
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class BulkEmployeeImportController : ControllerBase
    {
        private const string XlsxContentType =
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

        private readonly IMediator mediator;
        public BulkEmployeeImportController(IMediator _mediator) => mediator = _mediator;

        /// <summary>Downloads the .xlsx import template with lookup dropdowns.</summary>
        [HttpGet]
        public async Task<IActionResult> DownloadTemplate()
        {
            var bytes = await mediator.Send(new BuildEmployeeImportTemplate());
            return File(bytes, XlsxContentType, "EmployeeBulkImportTemplate.xlsx");
        }

        /// <summary>Uploads a completed template and inserts the rows. Returns a per-row result report.</summary>
        [HttpPost]
        [RequestSizeLimit(20_000_000)]
        public async Task<ActionResult<EmployeeImportResult>> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");
            if (!file.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                return BadRequest("Only .xlsx files are supported.");

            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);

            var result = await mediator.Send(new ImportEmployeeBulk(ms.ToArray(), GetCurrentUserId() ?? "import"));
            return Ok(result);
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
