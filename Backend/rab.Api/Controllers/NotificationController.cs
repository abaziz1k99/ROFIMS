using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly Entity _db;

        public NotificationController(Entity db)
        {
            _db = db;
        }

        private string GetCurrentUserId()
        {
            return User?.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/userdata")?.Value
                ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User?.FindFirst("sub")?.Value
                ?? User?.FindFirst("Id")?.Value
                ?? User?.Identity?.Name
                ?? "";
        }

        /// <summary>Get notifications for the current user, ordered by CreatedAt desc.</summary>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var list = await _db.UserNotification
                .Where(n => n.RecipientUserId == userId && !n.IsDeleted)
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new
                {
                    id = n.Id.ToString(),
                    type = n.Type,
                    title = n.Title,
                    message = n.Message,
                    link = n.Link,
                    data = n.DataJson,
                    read = n.IsRead,
                    createdAt = n.CreatedAt
                })
                .ToListAsync();

            return Ok(list);
        }

        /// <summary>Mark a single notification as read.</summary>
        [HttpPatch("{id}")]
        public async Task<IActionResult> MarkRead(long id)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var n = await _db.UserNotification
                .FirstOrDefaultAsync(x => x.Id == id && x.RecipientUserId == userId);
            if (n == null)
                return NotFound();

            n.IsRead = true;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>Mark all notifications for the current user as read.</summary>
        [HttpPatch]
        public async Task<IActionResult> MarkAllRead()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var list = await _db.UserNotification
                .Where(n => n.RecipientUserId == userId && !n.IsRead)
                .ToListAsync();
            foreach (var n in list)
                n.IsRead = true;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>Soft-delete a single notification (IsDeleted = true) so it no longer shows.</summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var n = await _db.UserNotification
                .FirstOrDefaultAsync(x => x.Id == id && x.RecipientUserId == userId);
            if (n == null)
                return NotFound();

            n.IsDeleted = true;
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
