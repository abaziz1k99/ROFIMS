using Commands.PreviousRABServiceInfo;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Queries.PreviousRABServiceInfo;
using rab.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ViewModels;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]

    public class PreviousRABServiceInfoController : ControllerBase
    {
        private IMediator mediator;
        public PreviousRABServiceInfoController(IMediator _mediator)
        {
            mediator = _mediator;
        }

        [HttpGet]
        public async Task<IQueryable<PreviousRABServiceInfo>> GetAll()
        {
            var data = new GetAllPreviousRABServiceInfo();
            return await mediator.Send(data);
        }
        [HttpGet("{EmployeeID}/{PreviousRABServiceID}")]
        public async Task<IQueryable<PreviousRABServiceInfo>> GetFilteredByKeysAsyn(Int32 EmployeeID, Int32 PreviousRABServiceID)
        {
            var data = new GetPreviousRABServiceInfoOnKeys(EmployeeID, PreviousRABServiceID);
            return await mediator.Send(data);
        }
        [HttpGet("{EmployeeID}/{PreviousRABServiceID}")]
        public async Task<IQueryable<PreviousRABServiceInfo>> GetOnConditionAsyn(Int32 EmployeeID, Int32 PreviousRABServiceID)
        {
            var data = new GetPreviousRABServiceInfoOnCondition(x => x.EmployeeID == EmployeeID && x.PreviousRABServiceID == PreviousRABServiceID);
            return await mediator.Send(data);
        }

        [HttpGet("{EmployeeID}")]
        public async Task<IQueryable<PreviousRABServiceInfo>> GetByEmployeeId(Int32 EmployeeID)
        {
            var data = new GetPreviousRABServiceInfoOnCondition(x => x.EmployeeID == EmployeeID);
            return await mediator.Send(data);
        }

        /// <summary>
        /// Gets previous RAB service records from vw_PreviousRABServiceInfo (with FK display names) by EmployeeID.
        /// </summary>
        [HttpGet("{EmployeeID}")]
        public async Task<ActionResult<List<VwPreviousRABServiceInfo>>> GetViewByEmployeeId(Int32 EmployeeID)
        {
            var result = await mediator.Send(new GetPreviousRABServiceViewByEmployeeId(EmployeeID));
            return Ok(result);
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] PreviousRABServiceInfo model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new InsertPreviousRABServiceInfo(model);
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
        public async Task<ResultViewModel> UpdateAsyn([FromBody] PreviousRABServiceInfo model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new UpdatePreviousRABServiceInfo(model);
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
        public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] PreviousRABServiceInfo model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new SaveUpdatePreviousRABServiceInfo(x => x.EmployeeID == model.EmployeeID && x.PreviousRABServiceID == model.PreviousRABServiceID, model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }

        [HttpDelete("{EmployeeID}/{PreviousRABServiceID}")]
        public async Task<ResultViewModel> DeleteAsyn(Int32 EmployeeID, Int32 PreviousRABServiceID)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new DeletePreviousRABServiceInfo(EmployeeID, PreviousRABServiceID);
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
