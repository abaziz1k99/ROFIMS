using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using rab.Api.Hubs;
using rab.Models;
using ViewModels;
using Commands.Chat;
using Queries.Chat;
using Identity.Models;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHubContext<ChatHub> _chatHub;

        public ChatController(IMediator mediator, UserManager<ApplicationUser> userManager, IHubContext<ChatHub> chatHub)
        {
            _mediator = mediator;
            _userManager = userManager;
            _chatHub = chatHub;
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

        [HttpGet]
        public async Task<ActionResult<List<ChatUserDto>>> GetChatUsers()
        {
            var currentUserId = GetCurrentUserId();
            var users = await _userManager.Users
                .Where(u => u.Id != currentUserId)
                .Select(u => new ChatUserDto
                {
                    UserId = u.Id,
                    UserName = u.UserName ?? u.Email ?? u.Id,
                    Email = u.Email ?? ""
                })
                .ToListAsync();
            return Ok(users);
        }

        [HttpGet]
        public async Task<ActionResult<List<DirectConversationDto>>> GetDirectConversations()
        {
            var userId = GetCurrentUserId();
            var list = await _mediator.Send(new GetDirectConversations(userId));
            return Ok(list ?? new List<DirectConversationDto>());
        }

        [HttpGet]
        public async Task<ActionResult<List<DirectMessage>>> GetDirectMessages([FromQuery] string otherUserId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 50)
        {
            if (string.IsNullOrWhiteSpace(otherUserId))
                return BadRequest("otherUserId is required");
            var userId = GetCurrentUserId();
            var list = await _mediator.Send(new GetDirectMessages(userId, otherUserId.Trim(), pageNumber, pageSize));
            return Ok(list ?? new List<DirectMessage>());
        }

        /// <summary>Full-text search across the current user's direct messages.</summary>
        [HttpGet]
        public async Task<ActionResult<List<DirectMessageSearchResultDto>>> SearchDirectMessages([FromQuery] string q, [FromQuery] int limit = 50)
        {
            if (string.IsNullOrWhiteSpace(q))
                return Ok(new List<DirectMessageSearchResultDto>());
            var userId = GetCurrentUserId();
            var list = await _mediator.Send(new SearchDirectMessages(userId, q.Trim(), limit));
            return Ok(list ?? new List<DirectMessageSearchResultDto>());
        }

        [HttpPost]
        public async Task<ActionResult<ResultViewModel>> SendDirectMessage([FromBody] SendDirectMessageRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.ReceiverUserId))
                return BadRequest("ReceiverUserId is required");
            var hasContent = !string.IsNullOrWhiteSpace(request.MessageContent);
            var hasAttachments = !string.IsNullOrWhiteSpace(request.Attachments);
            if (!hasContent && !hasAttachments)
                return BadRequest("Provide MessageContent or at least one attachment");
            var userId = GetCurrentUserId();
            if (User?.Identity?.IsAuthenticated == true && !string.IsNullOrWhiteSpace(request.SenderUserId))
                userId = request.SenderUserId.Trim();
            var command = new SendDirectMessage(
                userId,
                request.ReceiverUserId.Trim(),
                hasContent ? request.MessageContent.Trim() : string.Empty,
                hasAttachments ? request.Attachments : null);
            var result = await _mediator.Send(command);
            HttpContext.Response.StatusCode = result.StatusCode;
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ResultViewModel>> MarkDirectMessagesAsSeen([FromBody] MarkDirectMessagesAsSeenRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.SenderUserId))
                return BadRequest("SenderUserId is required");
            var userId = GetCurrentUserId();
            var command = new MarkDirectMessagesAsSeen(userId, request.SenderUserId.Trim());
            var result = await _mediator.Send(command);
            HttpContext.Response.StatusCode = result.StatusCode;
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ResultViewModel>> DeleteDirectMessage([FromBody] DeleteDirectMessageRequest request)
        {
            if (request?.MessageId <= 0)
                return BadRequest("MessageId is required");
            var userId = GetCurrentUserId();
            var command = new DeleteDirectMessage(request.MessageId, userId);
            var result = await _mediator.Send(command);
            HttpContext.Response.StatusCode = result.StatusCode;
            return Ok(result);
        }

        // ----- Group chat -----

        [HttpPost]
        public async Task<ActionResult<ResultViewModel>> CreateGroup([FromBody] CreateGroupRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.GroupName))
                return BadRequest("GroupName is required");
            var userId = GetCurrentUserId();
            var memberIds = request.MemberUserIds ?? new List<string>();
            var command = new CreateGroup(userId, request.GroupName.Trim(), memberIds);
            var result = await _mediator.Send(command);
            HttpContext.Response.StatusCode = result.StatusCode;
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<List<GroupDto>>> GetUserGroups()
        {
            var userId = GetCurrentUserId();
            var list = await _mediator.Send(new GetUserGroups(userId));
            if (list == null) list = new List<GroupDto>();
            foreach (var g in list)
            {
                var creator = await _userManager.FindByIdAsync(g.CreatedByUserId);
                g.CreatedByUserName = creator?.UserName ?? creator?.Email ?? g.CreatedByUserId;
            }
            return Ok(list);
        }

        [HttpGet]
        public async Task<ActionResult<List<GroupMemberDto>>> GetGroupMembers([FromQuery] long groupId)
        {
            if (groupId <= 0)
                return BadRequest("groupId is required");
            var list = await _mediator.Send(new GetGroupMembers(groupId));
            if (list == null) list = new List<GroupMemberDto>();
            foreach (var m in list)
            {
                var user = await _userManager.FindByIdAsync(m.UserId);
                m.UserName = user?.UserName ?? user?.Email ?? m.UserId;
                m.Email = user?.Email ?? "";
            }
            return Ok(list);
        }

        [HttpGet]
        public async Task<ActionResult<List<GroupMessageDto>>> GetGroupMessages([FromQuery] long groupId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 50)
        {
            if (groupId <= 0)
                return BadRequest("groupId is required");
            var userId = GetCurrentUserId();
            var list = await _mediator.Send(new GetGroupMessages(groupId, userId, pageNumber, pageSize));
            if (list == null) list = new List<GroupMessageDto>();
            foreach (var m in list)
            {
                var user = await _userManager.FindByIdAsync(m.SenderUserId);
                m.SenderUserName = user?.UserName ?? user?.Email ?? m.SenderUserId;
            }
            return Ok(list);
        }

        [HttpPost]
        public async Task<ActionResult<ResultViewModel>> SendGroupMessage([FromBody] SendGroupMessageRequest request)
        {
            if (request == null || request.GroupId <= 0)
                return BadRequest("GroupId is required");
            var hasContent = !string.IsNullOrWhiteSpace(request.MessageContent);
            var hasAttachments = !string.IsNullOrWhiteSpace(request.Attachments);
            if (!hasContent && !hasAttachments)
                return BadRequest("Provide MessageContent or at least one attachment");
            var userId = GetCurrentUserId();
            if (User?.Identity?.IsAuthenticated == true && !string.IsNullOrWhiteSpace(request.SenderUserId))
                userId = request.SenderUserId.Trim();
            var command = new SendGroupMessage(
                userId,
                request.GroupId,
                hasContent ? request.MessageContent.Trim() : string.Empty,
                hasAttachments ? request.Attachments : null);
            var result = await _mediator.Send(command);
            HttpContext.Response.StatusCode = result.StatusCode;
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ResultViewModel>> DeleteGroupMessage([FromBody] DeleteGroupMessageRequest request)
        {
            if (request?.MessageId <= 0)
                return BadRequest("MessageId is required");
            var userId = GetCurrentUserId();
            var command = new DeleteGroupMessage(request.MessageId, userId);
            var result = await _mediator.Send(command);
            HttpContext.Response.StatusCode = result.StatusCode;
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ResultViewModel>> AddGroupMembers([FromBody] AddGroupMembersRequest request)
        {
            if (request?.GroupId <= 0 || request?.UserIdsToAdd == null)
                return BadRequest("GroupId and UserIdsToAdd are required");
            var userId = GetCurrentUserId();
            var command = new AddGroupMembers(request.GroupId, userId, request.UserIdsToAdd);
            var result = await _mediator.Send(command);
            HttpContext.Response.StatusCode = result.StatusCode;
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ResultViewModel>> LeaveGroup([FromBody] LeaveGroupRequest request)
        {
            if (request?.GroupId <= 0)
                return BadRequest("GroupId is required");
            var userId = GetCurrentUserId();
            var command = new LeaveGroup(request.GroupId, userId);
            var result = await _mediator.Send(command);
            HttpContext.Response.StatusCode = result.StatusCode;
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ResultViewModel>> RemoveGroupMember([FromBody] RemoveGroupMemberRequest request)
        {
            if (request == null || request.GroupId <= 0 || string.IsNullOrWhiteSpace(request.UserIdToRemove))
                return BadRequest("GroupId and UserIdToRemove are required");
            var userId = GetCurrentUserId();
            var command = new RemoveGroupMember(request.GroupId, userId, request.UserIdToRemove.Trim());
            var result = await _mediator.Send(command);
            HttpContext.Response.StatusCode = result.StatusCode;
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ResultViewModel>> RenameGroup([FromBody] RenameGroupRequest request)
        {
            if (request == null || request.GroupId <= 0 || string.IsNullOrWhiteSpace(request.NewGroupName))
                return BadRequest("GroupId and NewGroupName are required");
            var userId = GetCurrentUserId();
            var command = new RenameGroup(request.GroupId, userId, request.NewGroupName.Trim(), request.RenamerDisplayName?.Trim());
            var result = await _mediator.Send(command);
            HttpContext.Response.StatusCode = result.StatusCode;

            if (result.StatusCode == 200 && result.Data is GroupMessage msg)
            {
                var newName = request.NewGroupName.Trim();
                var user = await _userManager.FindByIdAsync(userId);
                var senderName = user?.UserName ?? user?.Email ?? userId;
                var payload = new
                {
                    messageId = msg.MessageId,
                    groupId = msg.GroupId,
                    groupName = newName,
                    senderUserId = msg.SenderUserId,
                    senderName,
                    messageContent = msg.MessageContent,
                    attachments = msg.Attachments,
                    sentTime = msg.SentTime
                };
                await _chatHub.Clients.Group($"group_{msg.GroupId}").SendAsync("GroupMessageReceived", payload);
                await _chatHub.Clients.Group($"group_{msg.GroupId}").SendAsync("GroupRenamed", new { groupId = msg.GroupId, groupName = newName });
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ResultViewModel>> DeleteGroup([FromBody] DeleteGroupRequest request)
        {
            if (request == null || request.GroupId <= 0)
                return BadRequest("GroupId is required");
            var userId = GetCurrentUserId();
            var command = new DeleteGroup(request.GroupId, userId);
            var result = await _mediator.Send(command);
            HttpContext.Response.StatusCode = result.StatusCode;

            if (result.StatusCode == 200)
                await _chatHub.Clients.Group($"group_{request.GroupId}").SendAsync("GroupDeleted", new { groupId = request.GroupId });

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ResultViewModel>> SetGroupImage([FromBody] SetGroupImageRequest request)
        {
            if (request == null || request.GroupId <= 0)
                return BadRequest("GroupId is required");
            var userId = GetCurrentUserId();
            var command = new SetGroupImage(request.GroupId, userId, request.GroupImageFileId);
            var result = await _mediator.Send(command);
            HttpContext.Response.StatusCode = result.StatusCode;

            if (result.StatusCode == 200)
                await _chatHub.Clients.Group($"group_{request.GroupId}").SendAsync("GroupImageChanged",
                    new { groupId = request.GroupId, groupImageFileId = request.GroupImageFileId });

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ResultViewModel>> MarkGroupMessagesAsSeen([FromBody] MarkGroupMessagesAsSeenRequest request)
        {
            if (request?.GroupId <= 0)
                return BadRequest("GroupId is required");
            var userId = GetCurrentUserId();
            var messageIds = request.MessageIds ?? Array.Empty<long>();
            var command = new MarkGroupMessagesAsSeen(request.GroupId, userId, messageIds);
            var result = await _mediator.Send(command);
            HttpContext.Response.StatusCode = result.StatusCode;
            return Ok(result);
        }
    }

    public class MarkGroupMessagesAsSeenRequest
    {
        public long GroupId { get; set; }
        public long[] MessageIds { get; set; }
    }

    public class CreateGroupRequest
    {
        public string GroupName { get; set; }
        public List<string> MemberUserIds { get; set; }
    }

    public class SendGroupMessageRequest
    {
        public string SenderUserId { get; set; }
        public long GroupId { get; set; }
        public string MessageContent { get; set; }
        /// <summary>Optional JSON array of attachments: [{FileId, FileName, ContentType, Size}, ...].</summary>
        public string Attachments { get; set; }
    }

    public class DeleteGroupMessageRequest
    {
        public long MessageId { get; set; }
    }

    public class AddGroupMembersRequest
    {
        public long GroupId { get; set; }
        public List<string> UserIdsToAdd { get; set; }
    }

    public class LeaveGroupRequest
    {
        public long GroupId { get; set; }
    }

    public class RemoveGroupMemberRequest
    {
        public long GroupId { get; set; }
        public string UserIdToRemove { get; set; }
    }

    public class RenameGroupRequest
    {
        public long GroupId { get; set; }
        public string NewGroupName { get; set; }
        /// <summary>Display name (Rank + Name) of the renamer, used inside the system message text. Optional.</summary>
        public string RenamerDisplayName { get; set; }
    }

    public class DeleteGroupRequest
    {
        public long GroupId { get; set; }
    }

    public class SetGroupImageRequest
    {
        public long GroupId { get; set; }
        /// <summary>FileID returned by FileInformation/Upload. Pass null to clear the picture.</summary>
        public long? GroupImageFileId { get; set; }
    }

    public class MarkDirectMessagesAsSeenRequest
    {
        public string SenderUserId { get; set; }
    }

    public class DeleteDirectMessageRequest
    {
        public long MessageId { get; set; }
    }

    public class SendDirectMessageRequest
    {
        public string SenderUserId { get; set; }
        public string ReceiverUserId { get; set; }
        public string MessageContent { get; set; }
        /// <summary>Optional JSON array of attachments: [{FileId, FileName, ContentType, Size}, ...].</summary>
        public string Attachments { get; set; }
    }

    public class ChatUserDto
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
    }
}
