using System.Linq;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using rab.Models;
using Commands.EquivalentNameVacancyDistribution;
using Queries.EquivalentNameVacancyDistribution;
using ViewModels;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class EquivalentNameVacancyDistributionController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EquivalentNameVacancyDistributionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _mediator.Send(new GetAllEquivalentNameVacancyDistribution());
            var list = data?.ToList() ?? new System.Collections.Generic.List<EquivalentNameVacancyDistribution>();
            return Ok(list);
        }

        [HttpGet("{orgId}/{equivalentNameId}")]
        public async Task<IActionResult> GetByVacancy(int orgId, int equivalentNameId)
        {
            var data = await _mediator.Send(new GetEquivalentNameVacancyDistributionByVacancy(orgId, equivalentNameId));
            var list = data?.ToList() ?? new System.Collections.Generic.List<EquivalentNameVacancyDistribution>();
            return Ok(list);
        }

        [HttpPost]
        public async Task<ResultViewModel> Save([FromBody] EquivalentNameVacancyDistribution model)
        {
            var result = await _mediator.Send(new SaveEquivalentNameVacancyDistribution(model));
            if (result.StatusCode != 200) HttpContext.Response.StatusCode = result.StatusCode;
            return result;
        }

        [HttpPut]
        public async Task<ResultViewModel> Update([FromBody] EquivalentNameVacancyDistribution model)
        {
            var result = await _mediator.Send(new UpdateEquivalentNameVacancyDistribution(model));
            if (result.StatusCode != 200) HttpContext.Response.StatusCode = result.StatusCode;
            return result;
        }

        [HttpDelete("{id}")]
        public async Task<ResultViewModel> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteEquivalentNameVacancyDistribution(id));
            if (result.StatusCode != 200) HttpContext.Response.StatusCode = result.StatusCode;
            return result;
        }
    }
}
