using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.PresentStatusInfo;
using Queries.PresentStatusInfo;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]

    public class PresentStatusInfoController : ControllerBase
    {
        private IMediator mediator;
        public PresentStatusInfoController(IMediator _mediator)
        {
            mediator = _mediator;
        }

        [HttpGet]
        public async Task<IQueryable<PresentStatusInfo>> GetAll()
        {
            var data = new GetAllPresentStatusInfo();
            return await mediator.Send(data);
        }
        [HttpGet("{EmployeeID}")]
        public async Task<IQueryable<PresentStatusInfo>> GetByEmployeeIdAsyn(Int32 EmployeeID)
        {
            var data = new GetPresentStatusInfoOnCondition(x => x.EmployeeID == EmployeeID);
            return await mediator.Send(data);
        }
        [HttpGet("{PresentStatusID}/{EmployeeID}")]
        public async Task<IQueryable<PresentStatusInfo>> GetFilteredByKeysAsyn(Int32 PresentStatusID, Int32 EmployeeID)
        {
            var data = new GetPresentStatusInfoOnKeys(PresentStatusID, EmployeeID);
            return await mediator.Send(data);
        }

        [HttpGet("{PresentStatusID}/{EmployeeID}")]
        public async Task<IQueryable<PresentStatusInfo>> GetOnConditionAsyn(Int32 PresentStatusID, Int32 EmployeeID)
        {
            var data = new GetPresentStatusInfoOnCondition(x => x.PresentStatusID == PresentStatusID && x.EmployeeID == EmployeeID);
            return await mediator.Send(data);
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] PresentStatusInfo model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new InsertPresentStatusInfo(model);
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
        public async Task<ResultViewModel> UpdateAsyn([FromBody] PresentStatusInfo model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new UpdatePresentStatusInfo(model);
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
        public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] PresentStatusInfo model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new SaveUpdatePresentStatusInfo(x => x.PresentStatusID == model.PresentStatusID && x.EmployeeID == model.EmployeeID, model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }

        [HttpDelete("{PresentStatusID}/{EmployeeID}")]
        public async Task<ResultViewModel> DeleteAsyn(Int32 PresentStatusID, Int32 EmployeeID)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new DeletePresentStatusInfo(PresentStatusID, EmployeeID);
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

