using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Interfaces;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using rab.Api.Hubs;
using rab.Models;

namespace rab.Api.Services
{
    /// <summary>
    /// When a movement order is generated, notifies every user whose org-tree access
    /// scope covers the movement's destined RAB unit (the receiving side). A user's
    /// access node grants all its descendants, so the recipients are the users whose
    /// selected node is the destined unit itself OR any of its ancestors.
    /// Mirrors NoteSheetApprovalNotifier: persist a UserNotification row and push a
    /// real-time SignalR event, each wrapped in its own try/catch.
    /// </summary>
    public class MovementGeneratedNotifier : IMovementGeneratedNotifier
    {
        private readonly Entity _db;
        private readonly IHubContext<ChatHub> _hubContext;
        private readonly INotificationPersistService _persistService;
        private readonly IIdentityUserMemberTypeAccessQuery _memberTypeAccessQuery;
        private readonly ILogger<MovementGeneratedNotifier> _logger;
        private readonly OrganizationNotificationAccess _organizationAccess;

        public MovementGeneratedNotifier(
            Entity db,
            IHubContext<ChatHub> hubContext,
            INotificationPersistService persistService,
            IIdentityUserMemberTypeAccessQuery memberTypeAccessQuery,
            ILogger<MovementGeneratedNotifier> logger, OrganizationNotificationAccess organizationAccess)
        {
            _organizationAccess = organizationAccess;
            _db = db;
            _hubContext = hubContext;
            _persistService = persistService;
            _memberTypeAccessQuery = memberTypeAccessQuery;
            _logger = logger;
        }

        public async Task NotifyScopeUsersAsync(MovementInfo movement)
        {
            if (movement == null || movement.DestinedRABUnitId is not > 0)
                return;

            List<string> recipients;
            try
            {
                recipients = await GetScopeUserIdsAsync(movement.DestinedRABUnitId.Value);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "MovementGenerated: failed to resolve scope users for unit {UnitId} (movement {Id})",
                    movement.DestinedRABUnitId, movement.MovementId);
                return;
            }
            if (recipients.Count == 0) return;

            // Align with the pending-list scoping: that list is fail-closed on the
            // member-type allowlist, so only notify users who will actually SEE the
            // members on /posting/pending-joining-transfer-unit. A user with no
            // member-type access (empty allowlist) sees an empty list — skip them.
            recipients = await FilterByMemberTypeAccessAsync(recipients, movement);
            if (recipients.Count == 0)
            {
                _logger.LogWarning(
                    "MovementGenerated: no scope user passes the member-type allowlist for movement {Id} (unit {UnitId}) — nobody notified. Check IdentityUserMemberTypeAccess.",
                    movement.MovementId, movement.DestinedRABUnitId);
                return;
            }

            var unitName = await _db.CommonCode.AsNoTracking()
                .Where(c => c.CodeId == movement.DestinedRABUnitId.Value)
                .Select(c => c.CodeValueEN)
                .FirstOrDefaultAsync();

            var title = "Movement Order Generated";
            var message = $"Movement order {movement.LetterNo ?? $"#{movement.MovementId}"} generated for {unitName ?? "your unit"}.";

            // Link to the matching transfer-unit pending page (New vs Inter posting),
            // resolved from the movement's source notesheet.
            var link = "/posting/pending-joining-transfer-unit";
            if (movement.NoteSheetId is > 0)
            {
                var nsType = await _db.NoteSheetInfo.AsNoTracking()
                    .Where(n => n.NoteSheetId == movement.NoteSheetId.Value)
                    .Select(n => n.NoteSheetType)
                    .FirstOrDefaultAsync();
                if (nsType == rab.Model.Enums.NoteSheetType.InterPosting)
                    link = "/posting/pending-inter-joining-transfer-unit";
            }
            var payload = new
            {
                movementId = movement.MovementId,
                letterNo = movement.LetterNo,
                moveOrderType = movement.MoveOrderType,
                destinedRABUnitId = movement.DestinedRABUnitId,
                message
            };

            foreach (var userId in recipients)
            {
                if (!await _organizationAccess.CanReceiveAsync(userId, "MovementInfo", movement.MovementId)) continue;
                long? notificationId = null;
                try
                {
                    var id = await _persistService.PersistAsync(userId, "movementGenerated", title, message, link, payload, movement.MovementId);
                    if (id > 0) notificationId = id;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "MovementGenerated: failed to persist notification for user {UserId} (movement {Id})",
                        userId, movement.MovementId);
                }

                try
                {
                    await _hubContext.Clients.Group($"user_{userId}").SendAsync("MovementGenerated", new
                    {
                        movementId = movement.MovementId,
                        letterNo = movement.LetterNo,
                        moveOrderType = movement.MoveOrderType,
                        destinedRABUnitId = movement.DestinedRABUnitId,
                        message,
                        link,
                        notificationId
                    });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "MovementGenerated: SignalR send failed for user {UserId} (movement {Id})",
                        userId, movement.MovementId);
                }
            }

            _logger.LogInformation("MovementGenerated: notified {Count} scope user(s) for movement {Id} (unit {UnitId})",
                recipients.Count, movement.MovementId, movement.DestinedRABUnitId);
        }

        /// <summary>
        /// Drops recipients whose member-type allowlist would hide the movement's
        /// employees on the pending list (mirrors GetPendingPostingJoiningHandler's
        /// fail-closed member-type filter). Empty allowlist = no access = skip.
        /// On any lookup failure the recipient is kept (never lose a notification
        /// to a transient error).
        /// </summary>
        private async Task<List<string>> FilterByMemberTypeAccessAsync(List<string> recipients, MovementInfo movement)
        {
            // Member types of the employees on this movement.
            List<int> movementMemberTypes;
            try
            {
                var empIds = ParseIntArray(movement.EmployeeIds);
                movementMemberTypes = empIds.Count == 0
                    ? new List<int>()
                    : await _db.EmployeeInfo.AsNoTracking()
                        .Where(e => empIds.Contains(e.EmployeeID) && e.MemberType != null)
                        .Select(e => e.MemberType.Value)
                        .Distinct()
                        .ToListAsync();
            }
            catch
            {
                return recipients; // can't resolve — keep everyone
            }

            var kept = new List<string>();
            foreach (var userId in recipients)
            {
                try
                {
                    var allowed = await _memberTypeAccessQuery.GetMemberTypeIdsByUserIdAsync(userId);
                    if (allowed == null || allowed.Count == 0) continue; // fail-closed like the list
                    if (movementMemberTypes.Count > 0 && !movementMemberTypes.Any(mt => allowed.Contains(mt))) continue;
                    kept.Add(userId);
                }
                catch
                {
                    kept.Add(userId); // lookup failed — keep
                }
            }
            return kept;
        }

        private static List<int> ParseIntArray(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new List<int>();
            try
            {
                var arr = System.Text.Json.JsonSerializer.Deserialize<List<int>>(json);
                return arr ?? new List<int>();
            }
            catch { return new List<int>(); }
        }

        /// <summary>
        /// Users whose org-tree access covers the given unit: their selected access
        /// node is the unit itself or any ancestor of it (walk UP the parent chain).
        /// </summary>
        private async Task<List<string>> GetScopeUserIdsAsync(int destinedUnitId)
        {
            const string sql = @"
;WITH Anc AS (
    SELECT cc.CodeId, cc.ParentCodeId
    FROM CommonCode cc
    WHERE cc.CodeId = @unitId
    UNION ALL
    SELECT p.CodeId, p.ParentCodeId
    FROM CommonCode p
    INNER JOIN Anc a ON p.CodeId = a.ParentCodeId
)
SELECT DISTINCT ua.IdentityUserId AS Value
FROM IdentityUserRabUnitAccess ua
INNER JOIN Anc ON ua.RabUnitId = Anc.CodeId
OPTION (MAXRECURSION 32);";

            var p = new SqlParameter("@unitId", destinedUnitId);
            return await _db.Database.SqlQueryRaw<string>(sql, p).ToListAsync();
        }
    }
}
