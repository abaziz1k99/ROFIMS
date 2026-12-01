using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Commands.Notice;
using Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Queries.Notice;
using ViewModels;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class NoticeController : ControllerBase
    {
        private readonly IMediator mediator;
        private readonly INoticePublishNotifier publishNotifier;

        public NoticeController(IMediator _mediator, INoticePublishNotifier _publishNotifier)
        {
            mediator = _mediator;
            publishNotifier = _publishNotifier;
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

        private string GetActor()
        {
            return User.FindFirst(ClaimTypes.Email)?.Value
                ?? User.Identity?.Name
                ?? GetCurrentUserId();
        }

        /// <summary>All notices for the admin management grid.</summary>
        [HttpGet]
        public async Task<ActionResult<List<NoticeListDto>>> GetAll()
        {
            var data = await mediator.Send(new GetAllNotice());
            return Ok(data);
        }

        /// <summary>Active, non-expired notices visible to the current user.</summary>
        [HttpGet]
        public async Task<ActionResult<List<NoticeListDto>>> GetForCurrentUser()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();
            var data = await mediator.Send(new GetNoticesForUser(userId));
            return Ok(data);
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] NoticeSaveDto model)
        {
            model.NoticeId = 0;
            var publisherUserId = GetCurrentUserId();
            var responses = await mediator.Send(new SaveNotice(model, GetActor(), publisherUserId));
            HttpContext.Response.StatusCode = responses.StatusCode;

            // On a successful create, notify the audience (everyone but the publisher) — only if requested.
            if (model.SendNotification && responses.StatusCode == 200 && responses.Data is int newNoticeId && newNoticeId > 0)
            {
                await publishNotifier.NotifyPublishedAsync(newNoticeId, model.Topic, model.AudienceType,
                    model.RecipientUserIds, publisherUserId);
            }
            return responses;
        }

        [HttpPost]
        public async Task<ResultViewModel> UpdateAsyn([FromBody] NoticeSaveDto model)
        {
            var responses = await mediator.Send(new SaveNotice(model, GetActor(), GetCurrentUserId()));
            HttpContext.Response.StatusCode = responses.StatusCode;
            return responses;
        }

        [HttpPost("{noticeId}")]
        public async Task<ResultViewModel> DeactivateAsyn(int noticeId)
        {
            var responses = await mediator.Send(new DeactivateNotice(noticeId, GetActor()));
            HttpContext.Response.StatusCode = responses.StatusCode;
            return responses;
        }

        [HttpDelete("{noticeId}")]
        public async Task<ResultViewModel> DeleteAsyn(int noticeId)
        {
            var responses = await mediator.Send(new DeleteNotice(noticeId));
            HttpContext.Response.StatusCode = responses.StatusCode;
            return responses;
        }
    }
}
