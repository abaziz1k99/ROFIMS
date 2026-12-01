using System.Linq;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using rab.Models;
using Commands.MotherOrgRankVacancyDistribution;
using Queries.MotherOrgRankVacancyDistribution;
using ViewModels;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class MotherOrgRankVacancyDistributionController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MotherOrgRankVacancyDistributionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _mediator.Send(new GetAllMotherOrgRankVacancyDistribution());
            var list = data?.ToList() ?? new System.Collections.Generic.List<MotherOrgRankVacancyDistribution>();
            return Ok(list);
        }

        [HttpGet("{orgId}/{motherOrgRankId}")]
        public async Task<IActionResult> GetByVacancy(int orgId, int motherOrgRankId)
        {
            var data = await _mediator.Send(new GetMotherOrgRankVacancyDistributionByVacancy(orgId, motherOrgRankId));
            var list = data?.ToList() ?? new System.Collections.Generic.List<MotherOrgRankVacancyDistribution>();
            return Ok(list);
        }

        [HttpPost]
        public async Task<ResultViewModel> Save([FromBody] MotherOrgRankVacancyDistribution model)
        {
            var result = await _mediator.Send(new SaveMotherOrgRankVacancyDistribution(model));
            if (result.StatusCode != 200) HttpContext.Response.StatusCode = result.StatusCode;
            return result;
        }

        [HttpPut]
        public async Task<ResultViewModel> Update([FromBody] MotherOrgRankVacancyDistribution model)
        {
            var result = await _mediator.Send(new UpdateMotherOrgRankVacancyDistribution(model));
            if (result.StatusCode != 200) HttpContext.Response.StatusCode = result.StatusCode;
            return result;
        }

        [HttpDelete("{id}")]
        public async Task<ResultViewModel> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteMotherOrgRankVacancyDistribution(id));
            if (result.StatusCode != 200) HttpContext.Response.StatusCode = result.StatusCode;
            return result;
        }
    }
}
