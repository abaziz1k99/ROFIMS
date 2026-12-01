using Data;
using Identity.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Sms.Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("/[controller]/[action]")]
    [ApiController]
    public class LoginAuditController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public LoginAuditController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string search = null,
            [FromQuery] string status = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            var query = _db.LoginAudits.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(a => a.AttemptedEmail.ToLower().Contains(term)
                    || (a.IpAddress != null && a.IpAddress.Contains(term))
                    || (a.MacAddress != null && a.MacAddress.Contains(term)));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                if (status.Equals("success", StringComparison.OrdinalIgnoreCase))
                    query = query.Where(a => a.IsSuccess);
                else if (status.Equals("failed", StringComparison.OrdinalIgnoreCase))
                    query = query.Where(a => !a.IsSuccess);
            }

            if (fromDate.HasValue)
                query = query.Where(a => a.AttemptedAt >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(a => a.AttemptedAt <= toDate.Value);

            var totalRecords = await query.CountAsync();

            var data = await query
                .OrderByDescending(a => a.AttemptedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                data,
                totalRecords,
                page,
                pageSize
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var audit = await _db.LoginAudits.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
            if (audit == null)
                return NotFound();
            return Ok(audit);
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetByUserId(
            string userId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string status = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            var query = _db.LoginAudits.AsNoTracking()
                .Where(a => a.UserId == userId);

            if (!string.IsNullOrWhiteSpace(status))
            {
                if (status.Equals("success", StringComparison.OrdinalIgnoreCase))
                    query = query.Where(a => a.IsSuccess);
                else if (status.Equals("failed", StringComparison.OrdinalIgnoreCase))
                    query = query.Where(a => !a.IsSuccess);
            }

            if (fromDate.HasValue)
                query = query.Where(a => a.AttemptedAt >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(a => a.AttemptedAt <= toDate.Value);

            var totalRecords = await query.CountAsync();

            var data = await query
                .OrderByDescending(a => a.AttemptedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                data,
                totalRecords,
                page,
                pageSize
            });
        }
    }
}
