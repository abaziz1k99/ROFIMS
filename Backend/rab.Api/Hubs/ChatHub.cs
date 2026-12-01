using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using MediatR;
using Commands.Chat;
using Queries.Chat;
using Interfaces;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace rab.Api.Hubs
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    public class ChatHub : Hub
    {
        private readonly IMediator _mediator;
        private readonly IChatGroupMember _memberRepo;
        /// <summary>userId -> set of active connectionIds (a user can have multiple tabs/devices).</summary>
        private static readonly Dictionary<string, HashSet<string>> _userConnections = new();
        private static readonly object _connectionsLock = new();

        public ChatHub(IMediator mediator, IChatGroupMember memberRepo)
        {
            _mediator = mediator;
            _memberRepo = memberRepo;
        }

        public override async Task OnConnectedAsync()
        {
            var userId = GetCurrentUserId();
            if (!string.IsNullOrEmpty(userId))
            {
                bool firstConnection;
                lock (_connectionsLock)
                {
                    if (!_userConnections.TryGetValue(userId, out var set))
                    {
                        set = new HashSet<string>();
                        _userConnections[userId] = set;
                    }
                    firstConnection = set.Count == 0;
                    set.Add(Context.ConnectionId);
                }
                await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");

                // Auto-join every group SignalR group the user is a member of so live group events
                // (messages, renames, deletes) reach this connection even before they open a specific group.
                try
                {
                    var memberships = await _memberRepo.FindByConditionAsync(m => m.UserId == userId);
                    var groupIds = memberships.Select(m => m.GroupId).Distinct().ToList();
                    foreach (var gid in groupIds)
                    {
                        await Groups.AddToGroupAsync(Context.ConnectionId, $"group_{gid}");
                    }
                }
                catch { /* don't let a join failure block the connection */ }

                if (firstConnection)
                {
                    await Clients.Others.SendAsync("UserOnline", userId);
                }
                await base.OnConnectedAsync();
            }
        }

        /// <summary>Returns the currently online userIds. Called by clients on connect to bootstrap state.</summary>
        public Task<string[]> GetOnlineUsers()
        {
            lock (_connectionsLock)
            {
                return Task.FromResult(_userConnections.Keys.ToArray());
            }
        }

        /// <summary>Idempotent join — auto-join on connect covers this, but a newly-created group still needs it.</summary>
        public async Task JoinGroup(long groupId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"group_{groupId}");
        }

        /// <summary>
        /// Intentional no-op. Per-group SignalR subscription now lasts the lifetime of the connection so the floating
        /// chat widget can surface unread-message bubbles for groups the user isn't actively viewing. Membership
        /// changes (LeaveGroup command, RemoveGroupMember) are handled by their respective handlers, not this method.
        /// </summary>
        public Task LeaveGroup(long groupId)
        {
            _ = groupId;
            return Task.CompletedTask;
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            var userId = GetCurrentUserId();
            if (!string.IsNullOrEmpty(userId))
            {
                bool wentOffline = false;
                lock (_connectionsLock)
                {
                    if (_userConnections.TryGetValue(userId, out var set))
                    {
                        set.Remove(Context.ConnectionId);
                        if (set.Count == 0)
                        {
                            _userConnections.Remove(userId);
                            wentOffline = true;
                        }
                    }
                }
                if (wentOffline)
                {
                    await Clients.Others.SendAsync("UserOffline", userId);
                }
            }
            await base.OnDisconnectedAsync(exception);
        }

        public async Task SendDirectMessage(string senderUserIdFromClient, string receiverUserId, string content, string attachments = null)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (Context.User?.Identity?.IsAuthenticated == true && !string.IsNullOrWhiteSpace(senderUserIdFromClient))
                    userId = senderUserIdFromClient.Trim();
                var userName = Context.User?.FindFirst(ClaimTypes.Name)?.Value ?? userId;
                var receiverId = receiverUserId?.Trim();
                var hasContent = !string.IsNullOrWhiteSpace(content);
                var hasAttachments = !string.IsNullOrWhiteSpace(attachments);
                if (string.IsNullOrWhiteSpace(receiverId) || (!hasContent && !hasAttachments))
                {
                    await Clients.Caller.SendAsync("Error", "Receiver and either content or an attachment are required");
                    return;
                }
                var command = new SendDirectMessage(userId, receiverId, hasContent ? content : string.Empty, hasAttachments ? attachments : null);
                var result = await _mediator.Send(command);
                if (result.StatusCode == 200 && result.Data is rab.Models.DirectMessage message)
                {
                    var payload = new
                    {
                        messageId = message.MessageId,
                        senderUserId = message.SenderUserId,
                        receiverUserId = message.ReceiverUserId,
                        senderName = userName,
                        messageContent = message.MessageContent,
                        attachments = message.Attachments,
                        sentTime = message.SentTime,
                        isSeen = false
                    };
                    await Clients.Group($"user_{receiverId}").SendAsync("DirectMessageReceived", payload);
                    await Clients.Group($"user_{userId}").SendAsync("DirectMessageReceived", payload);
                }
                else
                    await Clients.Caller.SendAsync("Error", result.Description ?? "Failed to send");
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", ex.Message);
            }
        }

        public async Task MarkDirectMessagesAsSeen(string senderUserId)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(senderUserId)) return;
                var command = new MarkDirectMessagesAsSeen(userId, senderUserId.Trim());
                var result = await _mediator.Send(command);
                if (result.StatusCode == 200 && result.Data is List<long> messageIds && messageIds.Count > 0)
                {
                    await Clients.Group($"user_{senderUserId.Trim()}").SendAsync("DirectMessagesSeen", new { messageIds });
                }
            }
            catch { /* ignore */ }
        }

        public async Task DeleteDirectMessage(long messageId)
        {
            try
            {
                var userId = GetCurrentUserId();
                var command = new DeleteDirectMessage(messageId, userId);
                var result = await _mediator.Send(command);
                if (result.StatusCode == 200 && result.Data is rab.Models.DirectMessage msg)
                {
                    await Clients.Group($"user_{msg.SenderUserId}").SendAsync("DirectMessageDeleted", new { messageId = msg.MessageId });
                    await Clients.Group($"user_{msg.ReceiverUserId}").SendAsync("DirectMessageDeleted", new { messageId = msg.MessageId });
                }
                else if (result.StatusCode != 200)
                    await Clients.Caller.SendAsync("Error", result.Description);
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", ex.Message);
            }
        }

        public async Task SendGroupMessage(string senderUserIdFromClient, long groupId, string content, string attachments = null)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (Context.User?.Identity?.IsAuthenticated == true && !string.IsNullOrWhiteSpace(senderUserIdFromClient))
                    userId = senderUserIdFromClient.Trim();
                var userName = Context.User?.FindFirst(ClaimTypes.Name)?.Value ?? userId;
                var hasContent = !string.IsNullOrWhiteSpace(content);
                var hasAttachments = !string.IsNullOrWhiteSpace(attachments);
                if (groupId <= 0 || (!hasContent && !hasAttachments))
                {
                    await Clients.Caller.SendAsync("Error", "GroupId and either content or an attachment are required");
                    return;
                }
                var command = new SendGroupMessage(userId, groupId, hasContent ? content : string.Empty, hasAttachments ? attachments : null);
                var result = await _mediator.Send(command);
                if (result.StatusCode == 200 && result.Data is rab.Models.GroupMessage message)
                {
                    var groupName = await _mediator.Send(new GetGroupName(groupId));
                    var payload = new
                    {
                        messageId = message.MessageId,
                        groupId = message.GroupId,
                        groupName = groupName ?? "",
                        senderUserId = message.SenderUserId,
                        senderName = userName,
                        messageContent = message.MessageContent,
                        attachments = message.Attachments,
                        sentTime = message.SentTime
                    };
                    await Clients.Group($"group_{groupId}").SendAsync("GroupMessageReceived", payload);
                }
                else
                    await Clients.Caller.SendAsync("Error", result.Description ?? "Failed to send");
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", ex.Message);
            }
        }

        public async Task DeleteGroupMessage(long messageId)
        {
            try
            {
                var userId = GetCurrentUserId();
                var command = new DeleteGroupMessage(messageId, userId);
                var result = await _mediator.Send(command);
                if (result.StatusCode == 200 && result.Data is rab.Models.GroupMessage msg)
                {
                    await Clients.Group($"group_{msg.GroupId}").SendAsync("GroupMessageDeleted", new { messageId = msg.MessageId, groupId = msg.GroupId });
                }
                else if (result.StatusCode != 200)
                    await Clients.Caller.SendAsync("Error", result.Description);
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", ex.Message);
            }
        }

        public async Task MarkGroupMessagesAsSeen(long groupId, long[] messageIds)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrWhiteSpace(userId) || groupId <= 0) return;
                var ids = messageIds ?? System.Array.Empty<long>();
                var command = new MarkGroupMessagesAsSeen(groupId, userId, ids);
                var result = await _mediator.Send(command);
                if (result.StatusCode == 200 && result.Data is IList<long> markedIds && markedIds.Count > 0)
                {
                    await Clients.Group($"group_{groupId}").SendAsync("GroupMessagesSeen", new { messageIds = markedIds, groupId, seenByUserId = userId });
                }
            }
            catch { /* ignore */ }
        }

        private string GetCurrentUserId()
        {
            return Context.User?.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/userdata")?.Value
                ?? Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? Context.User?.FindFirst("sub")?.Value
                ?? Context.User?.FindFirst("Id")?.Value
                ?? Context.User?.Identity?.Name
                ?? string.Empty;
        }
    }
}
