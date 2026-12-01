using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.MovementLetterNumberConfig;
using Queries.MovementLetterNumberConfig;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class MovementLetterNumberConfigController : ControllerBase
    {
        private IMediator mediator;
        public MovementLetterNumberConfigController(IMediator _mediator)
        {
            mediator = _mediator;
        }

        [HttpGet]
        public async Task<IQueryable<MovementLetterNumberConfig>> GetAll()
        {
            var data = new GetAllMovementLetterNumberConfig();
            return await mediator.Send(data);
        }

        [HttpGet("{ConfigId}")]
        public async Task<IQueryable<MovementLetterNumberConfig>> GetFilteredByKeysAsyn(Int32 ConfigId)
        {
            var data = new GetMovementLetterNumberConfigOnKeys(ConfigId);
            return await mediator.Send(data);
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] MovementLetterNumberConfig model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new InsertMovementLetterNumberConfig(model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }

        [HttpPost]
        public async Task<ResultViewModel> UpdateAsyn([FromBody] MovementLetterNumberConfig model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new UpdateMovementLetterNumberConfig(model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] MovementLetterNumberConfig model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new SaveUpdateMovementLetterNumberConfig(x => x.ConfigId == model.ConfigId, model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }

        [HttpDelete("{ConfigId}")]
        public async Task<ResultViewModel> DeleteAsyn(Int32 ConfigId)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new DeleteMovementLetterNumberConfig(ConfigId);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }
    }
}
