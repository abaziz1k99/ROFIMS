using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.MOServHistory;
using Queries.MOServHistory;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]

    public class MOServHistoryController : ControllerBase
    {
        private IMediator mediator;
        public MOServHistoryController(IMediator _mediator)
        {
            mediator = _mediator;
        }

        [HttpGet]
        public async Task<IQueryable<MOServHistory>> GetAll()
        {
            var data = new GetAllMOServHistory();
            return await mediator.Send(data);
        }

        [HttpGet("{employeeId}")]
        public async Task<IQueryable<MOServHistory>> GetByEmployeeId(Int32 employeeId)
        {
            var data = new GetMOServHistoryOnCondition(x => x.EmployeeID == employeeId);
            var result = await mediator.Send(data);
            // Oldest posting first, so the rows read as a service history. Records with
            // no From date sort last rather than leading (nullable ASC would put them
            // first); ServiceTo then ServHisID break ties so the order is stable.
            return result
                .OrderBy(x => x.ServiceFrom == null)
                .ThenBy(x => x.ServiceFrom)
                .ThenBy(x => x.ServiceTo)
                .ThenBy(x => x.ServHisID);
        }

        [HttpGet("{ServHisID}")]
        public async Task<IQueryable<MOServHistory>> GetFilteredByKeysAsyn(Int32 ServHisID)
        {
            var data = new GetMOServHistoryOnKeys(ServHisID);
            return await mediator.Send(data);
        }

        [HttpGet("{ServHisID}")]
        public async Task<IQueryable<MOServHistory>> GetOnConditionAsyn(Int32 ServHisID)
        {
            var data = new GetMOServHistoryOnCondition(x => x.ServHisID == ServHisID);
            return await mediator.Send(data);
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] MOServHistory model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new InsertMOServHistory(model);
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
        public async Task<ResultViewModel> UpdateAsyn([FromBody] MOServHistory model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new UpdateMOServHistory(model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }


        /// <summary>Gets service history list from vw_MOServHistoryByEmployee by EmployeeId.</summary>
        [HttpGet("{employeeId}")]
        public async Task<ActionResult<List<MOServHistoryByEmployeeView>>> GetViewByEmployeeId(int employeeId)
        {
            var result = await mediator.Send(new Queries.MOServHistory.GetMOServHistoryByEmployeeView(employeeId));
            return Ok(result);
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] MOServHistory model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new SaveUpdateMOServHistory(x => x.ServHisID == model.ServHisID, model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }

        [HttpDelete("{ServHisID}")]
        public async Task<ResultViewModel> DeleteAsyn(Int32 ServHisID)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new DeleteMOServHistory(ServHisID);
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

