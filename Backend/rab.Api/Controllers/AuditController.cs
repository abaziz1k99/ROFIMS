using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using rab.Api.Services;
using ViewModels;

namespace Controllers
{
    /// <summary>
    /// Read-only CRUD audit log API. Routed at <c>rab/api/audit</c> so it sits under the
    /// same base the frontend uses (environment.apis.core).
    /// </summary>
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/audit")]
    [ApiController]
    public class AuditController : ControllerBase
    {
        private readonly IAuditQueryService _audit;

        public AuditController(IAuditQueryService audit) => _audit = audit;

        /// <summary>GET rab/api/audit - filtered, paginated, newest first.</summary>
        [HttpGet]
        public async Task<ActionResult<PagedResult<AuditLogDto>>> Get(
            [FromQuery] string tableName,
            [FromQuery] string action,
            [FromQuery] string userId,
            [FromQuery] string userName,
            [FromQuery] DateTime? fromUtc,
            [FromQuery] DateTime? toUtc,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken ct = default)
        {
            var result = await _audit.QueryAsync(new AuditLogQuery
            {
                TableName = tableName,
                Action = action,
                UserId = userId,
                UserName = userName,
                FromUtc = fromUtc,
                ToUtc = toUtc,
                Page = page,
                PageSize = pageSize
            }, ct);

            return Ok(result);
        }

        /// <summary>GET rab/api/audit/tables - distinct table names for the filter dropdown.</summary>
        [HttpGet("tables")]
        public async Task<ActionResult<List<string>>> Tables(CancellationToken ct = default)
            => Ok(await _audit.GetTableNamesAsync(ct));
    }
}
