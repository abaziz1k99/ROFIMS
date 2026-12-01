using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Commands.IdentityUserRabUnitAccess;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Queries.IdentityUserRabUnitAccess;
using ViewModels;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class IdentityUserRabUnitAccessController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly Identity.Interfaces.IUserAccessRuleService _accessRules;

        public IdentityUserRabUnitAccessController(IMediator mediator, Identity.Interfaces.IUserAccessRuleService accessRules)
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
        /// Replaces the full set of RAB Unit accesses for an identity user.
        /// An empty <c>rabUnitIds</c> list clears all accesses (user sees no RAB-Unit-scoped data).
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ResultViewModel>> SetAccesses([FromBody] SetUserRabUnitAccessesRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.UserId))
                return BadRequest("UserId is required.");

            if (!await _accessRules.CanForUserIdAsync(User?.FindFirst(ClaimTypes.Email)?.Value, request.UserId,
                    Identity.Models.UserAccessAction.Create, Identity.Models.UserAccessAction.Edit))
                return StatusCode(403, new ResultViewModel { StatusCode = 403, Description = "You are not allowed to change this user's RAB Unit access." });

            var currentUser = GetCurrentUser();
            var result = await _mediator.Send(new SetIdentityUserRabUnitAccesses(
                request.UserId,
                request.RabUnitIds ?? new List<int>(),
                currentUser,
                currentUser));

            HttpContext.Response.StatusCode = result.StatusCode;
            return Ok(result);
        }

        /// <summary>
        /// Returns ONLY the org-node IDs the admin explicitly picked for this user
        /// (may live at any tree level). Used by the edit form to pre-fill the
        /// tree picker. For data scoping, use <see cref="GetAccessibleOrgNodeIds"/>.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<int>>> GetByUserId([FromQuery] string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return Ok(new List<int>());

            var list = await _mediator.Send(new GetRabUnitIdsByUserId(userId));
            return Ok(list ?? new List<int>());
        }

        /// <summary>
        /// Returns the descendant CLOSURE of the user's selected org-nodes —
        /// i.e. every CommonCode.CodeId at any tree level the user can see.
        /// Resolved via a recursive CTE over CommonCode(ParentCodeId). This is
        /// what front-end caches and back-end data filters should consume.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<int>>> GetAccessibleOrgNodeIds([FromQuery] string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return Ok(new List<int>());

            var list = await _mediator.Send(new GetAccessibleOrgNodeIds(userId));
            return Ok(list ?? new List<int>());
        }

        /// <summary>
        /// Returns RAB Unit access per user (used by the User List panel to render chips).
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<UserRabUnitAccessDto>>> GetAllByUser()
        {
            var list = await _mediator.Send(new GetUserRabUnitAccesses());
            return Ok(list ?? new List<UserRabUnitAccessDto>());
        }
    }
}
