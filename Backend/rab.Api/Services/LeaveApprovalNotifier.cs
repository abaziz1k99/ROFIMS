using System;
using System.Threading.Tasks;
using Interfaces;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using rab.Api.Hubs;

namespace rab.Api.Services
{
    public class LeaveApprovalNotifier : ILeaveApprovalNotifier
    {
        private readonly IHubContext<ChatHub> _hubContext;
        private readonly IIdentityUserMappingQuery _mappingQuery;
        private readonly INotificationPersistService _persistService;
        private readonly ILogger<LeaveApprovalNotifier> _logger;
        private readonly OrganizationNotificationAccess _organizationAccess;

        public LeaveApprovalNotifier(IHubContext<ChatHub> hubContext, IIdentityUserMappingQuery mappingQuery, INotificationPersistService persistService, ILogger<LeaveApprovalNotifier> logger, OrganizationNotificationAccess organizationAccess)
        {
            _organizationAccess = organizationAccess;
            _hubContext = hubContext;
            _mappingQuery = mappingQuery;
            _persistService = persistService;
            _logger = logger;
        }

        public async Task NotifyApproverAsync(int leaveApplicationId, int applicantEmployeeId, int? finalApproverEmployeeId, DateOnly fromDate, DateOnly toDate, int leaveTypeId)
        {
            if (finalApproverEmployeeId == null || finalApproverEmployeeId <= 0)
            {
                _logger.LogWarning("LeaveApproval: No finalApproverEmployeeId for LeaveApplication {LeaveId}", leaveApplicationId);
                return;
            }

            string approverUserId;
            try
            {
                approverUserId = await _mappingQuery.GetUserIdByEmployeeIdAsync(finalApproverEmployeeId.Value);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "LeaveApproval: Failed to resolve user mapping for approver EmployeeId {EmpId} on LeaveApplication {LeaveId}", finalApproverEmployeeId.Value, leaveApplicationId);
                return;
            }
            if (string.IsNullOrWhiteSpace(approverUserId))
            {
                _logger.LogWarning("LeaveApproval: No IdentityUserMapping for approver EmployeeId {EmpId}. Map the approver at /identity/user-employee-mapping", finalApproverEmployeeId.Value);
                return;
            }

            if (!await _organizationAccess.CanReceiveAsync(approverUserId, "LeaveApplication", leaveApplicationId)) return;
            var message = "A leave application requires your approval.";
            var link = "/leave-application/list?section=pending&type=actionRequiredByMe";
            var payload = new
            {
                leaveApplicationId,
                applicantEmployeeId,
                fromDate = fromDate.ToString("yyyy-MM-dd"),
                toDate = toDate.ToString("yyyy-MM-dd"),
                leaveTypeId,
                message
            };

            long? notificationId = null;
            try
            {
                var id = await _persistService.PersistAsync(approverUserId, "leaveApproval", "Leave Approval", message, link, payload, leaveApplicationId);
                if (id > 0) notificationId = id;
            }
            catch (Exception ex)
            {
                // Log full chain — when Entity is poisoned by an upstream change-tracker conflict the
                // useful detail is in InnerException, not the top-level message.
                _logger.LogError(ex, "LeaveApproval: Failed to persist notification for user {UserId} on LeaveApplication {LeaveId}. Inner: {Inner}", approverUserId, leaveApplicationId, ex.InnerException?.Message);
            }

            // Real-time SignalR is independent of the persist write — wrap it separately so a DB
            // failure above doesn't take it down (and vice versa).
            try
            {
                var signalrPayload = new
                {
                    leaveApplicationId,
                    applicantEmployeeId,
                    fromDate = fromDate.ToString("yyyy-MM-dd"),
                    toDate = toDate.ToString("yyyy-MM-dd"),
                    leaveTypeId,
                    message,
                    notificationId
                };
                await _hubContext.Clients.Group($"user_{approverUserId}").SendAsync("LeaveApprovalRequested", signalrPayload);
                _logger.LogInformation("LeaveApproval: Sent SignalR notification to user {UserId} for LeaveApplication {LeaveId} (persistedId={PersistedId})", approverUserId, leaveApplicationId, notificationId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "LeaveApproval: SignalR send failed for user {UserId} on LeaveApplication {LeaveId}", approverUserId, leaveApplicationId);
            }
        }

        public async Task NotifyReturnedAsync(int leaveApplicationId, int applicantEmployeeId, int returnedByEmployeeId, string reason)
        {
            if (applicantEmployeeId <= 0)
            {
                _logger.LogWarning("LeaveReturn: No applicantEmployeeId for LeaveApplication {LeaveId}", leaveApplicationId);
                return;
            }

            string applicantUserId;
            try
            {
                applicantUserId = await _mappingQuery.GetUserIdByEmployeeIdAsync(applicantEmployeeId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "LeaveReturn: Failed to resolve user mapping for applicant EmployeeId {EmpId} on LeaveApplication {LeaveId}", applicantEmployeeId, leaveApplicationId);
                return;
            }
            if (string.IsNullOrWhiteSpace(applicantUserId))
            {
                _logger.LogWarning("LeaveReturn: No IdentityUserMapping for applicant EmployeeId {EmpId}", applicantEmployeeId);
                return;
            }

            if (!await _organizationAccess.CanReceiveAsync(applicantUserId, "LeaveApplication", leaveApplicationId)) return;
            var message = "Your leave application was returned for corrections.";
            var link = $"/leave-application/apply?id={leaveApplicationId}";
            var payload = new
            {
                leaveApplicationId,
                applicantEmployeeId,
                returnedByEmployeeId,
                reason = reason ?? string.Empty,
                message
            };

            long? notificationId = null;
            try
            {
                var id = await _persistService.PersistAsync(applicantUserId, "leaveReturn", "Leave Returned", message, link, payload, leaveApplicationId);
                if (id > 0) notificationId = id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "LeaveReturn: Failed to persist notification for user {UserId} on LeaveApplication {LeaveId}. Inner: {Inner}", applicantUserId, leaveApplicationId, ex.InnerException?.Message);
            }

            try
            {
                var signalrPayload = new
                {
                    leaveApplicationId,
                    applicantEmployeeId,
                    returnedByEmployeeId,
                    reason = reason ?? string.Empty,
                    message,
                    notificationId
                };
                await _hubContext.Clients.Group($"user_{applicantUserId}").SendAsync("LeaveReturned", signalrPayload);
                _logger.LogInformation("LeaveReturn: Sent SignalR notification to user {UserId} for LeaveApplication {LeaveId} (persistedId={PersistedId})", applicantUserId, leaveApplicationId, notificationId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "LeaveReturn: SignalR send failed for user {UserId} on LeaveApplication {LeaveId}", applicantUserId, leaveApplicationId);
            }
        }
    }
}
