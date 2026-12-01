using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.PromotionInfo;
using Queries.PromotionInfo;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]

    public class PromotionInfoController : ControllerBase
    {
        private IMediator mediator;
        public PromotionInfoController(IMediator _mediator)
        {
            mediator = _mediator;
        }

        [HttpGet]
        public async Task<IQueryable<PromotionInfo>> GetAll()
        {
            var data = new GetAllPromotionInfo();
            return await mediator.Send(data);
        }

        [HttpGet("{employeeId}")]
        public async Task<IQueryable<PromotionInfo>> GetByEmployeeId(Int32 employeeId)
        {
            var data = new GetPromotionInfoOnCondition(x => x.EmployeeID == employeeId);
            var result = await mediator.Send(data);
            // Oldest promotion first, so the rows read as a career progression. Records
            // with no promotion date sort last rather than leading (nullable ASC would
            // put them first); PromotionID breaks ties so the order is stable.
            return result
                .OrderBy(x => x.PromotedDate == null)
                .ThenBy(x => x.PromotedDate)
                .ThenBy(x => x.PromotionID);
        }

        /// <summary>Gets promotion list from vw_PromotionInfoByEmployee by EmployeeId.</summary>
        [HttpGet("{employeeId}")]
        public async Task<ActionResult<List<PromotionInfoByEmployeeView>>> GetViewByEmployeeId(int employeeId)
        {
            var result = await mediator.Send(new Queries.PromotionInfo.GetPromotionInfoByEmployeeView(employeeId));
            return Ok(result);
        }

        [HttpGet("ByKeys/{EmployeeID}/{PromotionID}")]
        public async Task<IQueryable<PromotionInfo>> GetFilteredByKeysAsyn(Int32 EmployeeID, Int32 PromotionID)
        {
            var data = new GetPromotionInfoOnKeys(EmployeeID, PromotionID);
            return await mediator.Send(data);
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] PromotionInfo model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                model.PromotionID = 0;
                var data = new InsertPromotionInfo(model);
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
        public async Task<ResultViewModel> UpdateAsyn([FromBody] PromotionInfo model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new UpdatePromotionInfo(model);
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
        public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] PromotionInfo model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new SaveUpdatePromotionInfo(x => x.EmployeeID == model.EmployeeID && x.PromotionID == model.PromotionID, model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }

        [HttpDelete("{EmployeeID}/{PromotionID}")]
        public async Task<ResultViewModel> DeleteAsyn(Int32 EmployeeID, Int32 PromotionID)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new DeletePromotionInfo(EmployeeID, PromotionID);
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

