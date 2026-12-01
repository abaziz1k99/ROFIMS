using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Commands.IdentityUserMemberTypeAccess;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Queries.IdentityUserMemberTypeAccess;
using ViewModels;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class IdentityUserMemberTypeAccessController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly Identity.Interfaces.IUserAccessRuleService _accessRules;

        public IdentityUserMemberTypeAccessController(IMediator mediator, Identity.Interfaces.IUserAccessRuleService accessRules)
        {
            _mediator = mediator;
            _accessRules = accessRules;
        }

        private string GetCurrentUser()
        {
            return User?.FindFirst(ClaimTypes.Email)?.Value
                ?? User?.FindFirst(ClaimTypes.Name)?.Value
                ?? User?.Identity?.Name
                ?? "System";
        }

        /// <summary>
        /// Replaces the full set of Member Type accesses for an identity user.
        /// An empty <c>memberTypeIds</c> list clears all accesses (user sees no member-type-scoped data).
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ResultViewModel>> SetAccesses([FromBody] SetUserMemberTypeAccessesRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.UserId))
                return BadRequest("UserId is required.");

            if (!await _accessRules.CanForUserIdAsync(User?.FindFirst(ClaimTypes.Email)?.Value, request.UserId,
                    Identity.Models.UserAccessAction.Create, Identity.Models.UserAccessAction.Edit))
                return StatusCode(403, new ResultViewModel { StatusCode = 403, Description = "You are not allowed to change this user's member-type access." });

            var currentUser = GetCurrentUser();
            var result = await _mediator.Send(new SetIdentityUserMemberTypeAccesses(
                request.UserId,
                request.MemberTypeIds ?? new List<int>(),
                currentUser,
                currentUser));

            HttpContext.Response.StatusCode = result.StatusCode;
            return Ok(result);
        }

        /// <summary>
        /// Returns the list of Member Type (CommonCode.CodeId) IDs the given user can access.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<int>>> GetByUserId([FromQuery] string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return Ok(new List<int>());

            var list = await _mediator.Send(new GetMemberTypeIdsByUserId(userId));
            return Ok(list ?? new List<int>());
        }

        /// <summary>
        /// Returns member-type access per user (used by the User List panel to render chips).
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<UserMemberTypeAccessDto>>> GetAllByUser()
        {
            var list = await _mediator.Send(new GetUserMemberTypeAccesses());
            return Ok(list ?? new List<UserMemberTypeAccessDto>());
        }
    }
}
