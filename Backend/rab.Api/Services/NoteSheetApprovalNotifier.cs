using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Interfaces;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using rab.Api.Hubs;
using rab.Model.Enums;
using rab.Models;

namespace rab.Api.Services
{
    /// <summary>
    /// Notifies the note-sheet's current pending approver. Mirrors LeaveApprovalNotifier:
    /// persist a UserNotification row and push a real-time SignalR event, each wrapped in its
    /// own try/catch so one failing does not take down the other (or the caller).
    /// </summary>
    public class NoteSheetApprovalNotifier : INoteSheetApprovalNotifier
    {
        private readonly IHubContext<ChatHub> _hubContext;
        private readonly IIdentityUserMappingQuery _mappingQuery;
        private readonly INotificationPersistService _persistService;
        private readonly ILogger<NoteSheetApprovalNotifier> _logger;
        private readonly OrganizationNotificationAccess _organizationAccess;

        public NoteSheetApprovalNotifier(IHubContext<ChatHub> hubContext, IIdentityUserMappingQuery mappingQuery, INotificationPersistService persistService, ILogger<NoteSheetApprovalNotifier> logger, OrganizationNotificationAccess organizationAccess)
        {
            _organizationAccess = organizationAccess;
            _hubContext = hubContext;
            _mappingQuery = mappingQuery;
            _persistService = persistService;
            _logger = logger;
        }

        public async Task NotifyCurrentApproverAsync(NoteSheetInfo entity)
        {
            if (entity == null) return;

            var approverEmployeeId = ResolveCurrentApproverEmployeeId(entity);
            if (approverEmployeeId is not > 0)
            {
                _logger.LogWarning("NoteSheetApproval: No current approver for NoteSheet {Id} at status '{Status}'", entity.NoteSheetId, entity.CurrentStatus);
                return;
            }

            string approverUserId;
            try
            {
                approverUserId = await _mappingQuery.GetUserIdByEmployeeIdAsync(approverEmployeeId.Value);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "NoteSheetApproval: Failed to resolve user mapping for approver EmployeeId {EmpId} on NoteSheet {Id}", approverEmployeeId.Value, entity.NoteSheetId);
                return;
            }
            if (string.IsNullOrWhiteSpace(approverUserId))
            {
                _logger.LogWarning("NoteSheetApproval: No IdentityUserMapping for approver EmployeeId {EmpId} on NoteSheet {Id}. Map the approver at /identity/user-employee-mapping", approverEmployeeId.Value, entity.NoteSheetId);
                return;
            }

            if (!await _organizationAccess.CanReceiveAsync(approverUserId, "NoteSheetInfo", entity.NoteSheetId)) return;
            var stageLabel = StageLabel(entity.CurrentStatus);
            var title = $"{TypeLabel(entity.NoteSheetType)} Note-Sheet";
            var message = $"{entity.NoteSheetNo}: pending your {stageLabel} approval.";
            var link = LinkForType(entity.NoteSheetType);
            var payload = new
            {
                noteSheetId = entity.NoteSheetId,
                noteSheetType = entity.NoteSheetType,
                noteSheetNo = entity.NoteSheetNo,
                stage = entity.CurrentStatus,
                message
            };

            long? notificationId = null;
            try
            {
                var id = await _persistService.PersistAsync(approverUserId, "noteSheetApproval", title, message, link, payload, entity.NoteSheetId);
                if (id > 0) notificationId = id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "NoteSheetApproval: Failed to persist notification for user {UserId} on NoteSheet {Id}. Inner: {Inner}", approverUserId, entity.NoteSheetId, ex.InnerException?.Message);
            }

            try
            {
                var signalrPayload = new
                {
                    noteSheetId = entity.NoteSheetId,
                    noteSheetType = entity.NoteSheetType,
                    noteSheetNo = entity.NoteSheetNo,
                    stage = entity.CurrentStatus,
                    message,
                    link,
                    notificationId
                };
                await _hubContext.Clients.Group($"user_{approverUserId}").SendAsync("NoteSheetApprovalRequested", signalrPayload);
                _logger.LogInformation("NoteSheetApproval: Sent SignalR notification to user {UserId} for NoteSheet {Id} (persistedId={PersistedId})", approverUserId, entity.NoteSheetId, notificationId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "NoteSheetApproval: SignalR send failed for user {UserId} on NoteSheet {Id}", approverUserId, entity.NoteSheetId);
            }
        }

        /// <summary>The EmployeeId currently expected to act, based on the workflow stage.</summary>
        private static int? ResolveCurrentApproverEmployeeId(NoteSheetInfo e)
        {
            switch (e.CurrentStatus)
            {
                case NoteSheetCurrentStatus.Initiator:
                    return e.InitiatorId;
                case NoteSheetCurrentStatus.FinalApproval:
                    return e.FinalApprovalId;
                case NoteSheetCurrentStatus.Recommender:
                    var pending = ParseRecommenders(e.RecommendersJson)
                        .OrderBy(r => r.RecomenderNo)
                        .FirstOrDefault(r => r.RecomenderStatus == ApprovalStatus.Pending);
                    return pending?.RecomenderId;
                default:
                    return null;
            }
        }

        private static List<RecommenderJson> ParseRecommenders(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new List<RecommenderJson>();
            try { return JsonSerializer.Deserialize<List<RecommenderJson>>(json) ?? new List<RecommenderJson>(); }
            catch { return new List<RecommenderJson>(); }
        }

        private static string StageLabel(string status) => status switch
        {
            NoteSheetCurrentStatus.Initiator     => "Initiator",
            NoteSheetCurrentStatus.Recommender   => "Recommender",
            NoteSheetCurrentStatus.FinalApproval => "Final",
            _ => "approval"
        };

        private static string TypeLabel(string type) => type switch
        {
            NoteSheetType.NewPosting   => "New Posting",
            NoteSheetType.InterPosting => "Inter-Posting",
            NoteSheetType.ExBDLeave    => "Ex-BD Leave",
            _ => "General"
        };

        private static string LinkForType(string type) => type switch
        {
            NoteSheetType.ExBDLeave    => "/notesheet-list/my-approval-ex-bd-leave",
            NoteSheetType.NewPosting   => "/notesheet-list/my-approval-new-posting",
            NoteSheetType.InterPosting => "/notesheet-list/my-approval-inter-posting",
            _ => "/notesheet-list/my-approval"
        };
    }
}
