using System.Linq;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using rab.Models;
using Commands.MotherOrgVacancyLock;
using Queries.MotherOrgVacancyLock;
using ViewModels;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class MotherOrgVacancyLockController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MotherOrgVacancyLockController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{orgId}")]
        public async Task<IActionResult> GetByOrg(int orgId)
        {
            var data = await _mediator.Send(new GetMotherOrgVacancyLocksByOrg(orgId));
            var list = data?.ToList() ?? new System.Collections.Generic.List<MotherOrgVacancyLock>();
            return Ok(list);
        }

        [HttpPost]
        public async Task<ResultViewModel> Set([FromBody] MotherOrgVacancyLock model)
        {
            var result = await _mediator.Send(new SetMotherOrgVacancyLock(model));
            if (result.StatusCode != 200) HttpContext.Response.StatusCode = result.StatusCode;
            return result;
        }
    }
}
