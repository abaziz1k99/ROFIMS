using System.Linq;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using rab.Models;
using Commands.EquivalentNameVacancyLock;
using Queries.EquivalentNameVacancyLock;
using ViewModels;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class EquivalentNameVacancyLockController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EquivalentNameVacancyLockController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{orgId}")]
        public async Task<IActionResult> GetByOrg(int orgId)
        {
            var data = await _mediator.Send(new GetEquivalentNameVacancyLocksByOrg(orgId));
            var list = data?.ToList() ?? new System.Collections.Generic.List<EquivalentNameVacancyLock>();
            return Ok(list);
        }

        [HttpPost]
        public async Task<ResultViewModel> Set([FromBody] EquivalentNameVacancyLock model)
        {
            var result = await _mediator.Send(new SetEquivalentNameVacancyLock(model));
            if (result.StatusCode != 200) HttpContext.Response.StatusCode = result.StatusCode;
            return result;
        }
    }
}
