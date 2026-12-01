using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.LeaveCardNumberConfig;
using Queries.LeaveCardNumberConfig;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]

    public class LeaveCardNumberConfigController : ControllerBase
    {
        private IMediator mediator;
        public LeaveCardNumberConfigController(IMediator _mediator)
        {
            mediator = _mediator;
        }

        [HttpGet]
        public async Task<IQueryable<LeaveCardNumberConfig>> GetAll()
        {
            var data = new GetAllLeaveCardNumberConfig();
            return await mediator.Send(data);
        }

        [HttpGet("{ConfigId}")]
        public async Task<IQueryable<LeaveCardNumberConfig>> GetFilteredByKeysAsyn(Int32 ConfigId)
        {
            var data = new GetLeaveCardNumberConfigOnKeys(ConfigId);
            return await mediator.Send(data);
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] LeaveCardNumberConfig model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new InsertLeaveCardNumberConfig(model);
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
        public async Task<ResultViewModel> UpdateAsyn([FromBody] LeaveCardNumberConfig model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new UpdateLeaveCardNumberConfig(model);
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
        public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] LeaveCardNumberConfig model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new SaveUpdateLeaveCardNumberConfig(x => x.ConfigId == model.ConfigId, model);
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
                var data = new DeleteLeaveCardNumberConfig(ConfigId);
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
