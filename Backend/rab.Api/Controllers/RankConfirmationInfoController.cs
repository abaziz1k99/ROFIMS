using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.RankConfirmationInfo;
using Queries.RankConfirmationInfo;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]

    public class RankConfirmationInfoController : ControllerBase
    {
        private IMediator mediator;
        public RankConfirmationInfoController(IMediator _mediator)
        {
            mediator = _mediator;
        }

        [HttpGet]
        public async Task<IQueryable<RankConfirmationInfo>> GetAll()
        {
            var data = new GetAllRankConfirmationInfo();
            return await mediator.Send(data);
        }

        [HttpGet("{employeeId}")]
        public async Task<IQueryable<RankConfirmationInfo>> GetByEmployeeId(Int32 employeeId)
        {
            var data = new GetRankConfirmationInfoOnCondition(x => x.EmployeeId == employeeId);
            return await mediator.Send(data);
        }

        [HttpGet("ByKeys/{EmployeeId}/{RankConfirmId}")]
        public async Task<IQueryable<RankConfirmationInfo>> GetFilteredByKeysAsyn(Int32 EmployeeId, Int32 RankConfirmId)
        {
            var data = new GetRankConfirmationInfoOnKeys(EmployeeId, RankConfirmId);
            return await mediator.Send(data);
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] RankConfirmationInfo model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                model.RankConfirmId = 0;
                var data = new InsertRankConfirmationInfo(model);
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
        public async Task<ResultViewModel> UpdateAsyn([FromBody] RankConfirmationInfo model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new UpdateRankConfirmationInfo(model);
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
        public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] RankConfirmationInfo model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new SaveUpdateRankConfirmationInfo(x => x.EmployeeId == model.EmployeeId && x.RankConfirmId == model.RankConfirmId, model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }

        [HttpDelete("{EmployeeId}/{RankConfirmId}")]
        public async Task<ResultViewModel> DeleteAsyn(Int32 EmployeeId, Int32 RankConfirmId)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new DeleteRankConfirmationInfo(EmployeeId, RankConfirmId);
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

