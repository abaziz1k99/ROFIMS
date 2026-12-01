using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Commands.IdentityUserMapping;
using Identity.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Queries.IdentityUserMapping;
using ViewModels;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class IdentityUserMappingController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IIdentityService _identityService;
        private readonly IUserAccessRuleService _accessRules;

        public IdentityUserMappingController(IMediator mediator, IIdentityService identityService, IUserAccessRuleService accessRules)
        {
            _mediator = mediator;
            _identityService = identityService;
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
        /// Returns all identity users with their mapped employee (if any) from IdentityUserMapping table.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<IdentityUserMappingDto>>> GetMappings()
        {
            var users = (await _identityService.GetAllUsers()).ToList();
            if (users == null || users.Count == 0)
                return Ok(new List<IdentityUserMappingDto>());

            var mappingDtos = await _mediator.Send(new GetIdentityUserMappingDtos());
            var mappingByUserId = mappingDtos.ToDictionary(m => m.UserId, m => m);

            var result = users.Select(u => new IdentityUserMappingDto
            {
                UserId = u.Id,
                Email = u.Email ?? "",
                UserName = u.UserName ?? "",
                EmployeeId = mappingByUserId.TryGetValue(u.Id, out var m) ? m.EmployeeId : null,
                EmployeeName = mappingByUserId.TryGetValue(u.Id, out var m2) ? m2.EmployeeName : null,
                EmployeeNameBN = mappingByUserId.TryGetValue(u.Id, out var nameBn) ? nameBn.EmployeeNameBN : null,
                RABID = mappingByUserId.TryGetValue(u.Id, out var m3) ? m3.RABID : null,
                ServiceId = mappingByUserId.TryGetValue(u.Id, out var m4) ? m4.ServiceId : null,
                Rank = mappingByUserId.TryGetValue(u.Id, out var m5) ? m5.Rank : null,
                RankBN = mappingByUserId.TryGetValue(u.Id, out var rankBn) ? rankBn.RankBN : null,
                MemberType = mappingByUserId.TryGetValue(u.Id, out var m6) ? m6.MemberType : null,
                Appointment = mappingByUserId.TryGetValue(u.Id, out var m7) ? m7.Appointment : null,
                AppointmentBN = mappingByUserId.TryGetValue(u.Id, out var appointmentBn) ? appointmentBn.AppointmentBN : null
            }).ToList();

            return Ok(result);
        }

        /// <summary>
        /// Sets or updates the employee mapping for an identity user in IdentityUserMapping table.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ResultViewModel>> SetMapping([FromBody] SetIdentityUserEmployeeMappingRequest request)
        {
            if (string.IsNullOrEmpty(request?.UserId) || request.EmployeeId <= 0)
                return BadRequest("UserId and EmployeeId are required.");

            if (!await _accessRules.CanForUserIdAsync(User?.FindFirst(ClaimTypes.Email)?.Value, request.UserId,
                    Identity.Models.UserAccessAction.Create, Identity.Models.UserAccessAction.Edit))
                return StatusCode(403, new ResultViewModel { StatusCode = 403, Description = "You are not allowed to change this user's employee mapping." });

            var currentUser = GetCurrentUser();
            var result = await _mediator.Send(new SaveOrUpdateIdentityUserMapping(
                request.UserId,
                request.EmployeeId,
                currentUser,
                currentUser));

            HttpContext.Response.StatusCode = result.StatusCode;
            return Ok(result);
        }

        /// <summary>
        /// Clears the employee mapping for an identity user (removes row from IdentityUserMapping).
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ResultViewModel>> ClearMapping([FromBody] ClearIdentityUserMappingRequest request)
        {
            if (string.IsNullOrEmpty(request?.UserId))
                return BadRequest("UserId is required.");

            if (!await _accessRules.CanForUserIdAsync(User?.FindFirst(ClaimTypes.Email)?.Value, request.UserId,
                    Identity.Models.UserAccessAction.Edit))
                return StatusCode(403, new ResultViewModel { StatusCode = 403, Description = "You are not allowed to change this user's employee mapping." });

            var result = await _mediator.Send(new ClearIdentityUserMapping(request.UserId));
            HttpContext.Response.StatusCode = result.StatusCode;
            return Ok(result);
        }

        /// <summary>
        /// Returns employees for dropdown (EmployeeID, FullNameEN, RABID, ServiceId). Limit 2000.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<EmployeeDropdownDto>>> GetEmployeesForDropdown([FromQuery] string search = null)
        {
            var list = await _mediator.Send(new GetEmployeesForDropdownQuery(search));
            return Ok(list);
        }
    }

    public class SetIdentityUserEmployeeMappingRequest
    {
        public string UserId { get; set; }
        public int EmployeeId { get; set; }
    }

    public class ClearIdentityUserMappingRequest
    {
        public string UserId { get; set; }
    }
}
