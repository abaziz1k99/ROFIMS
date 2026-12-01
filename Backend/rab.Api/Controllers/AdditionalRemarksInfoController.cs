using System;
using rab.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Commands.AdditionalRemarksInfo;
using Queries.AdditionalRemarksInfo;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]

    public class AdditionalRemarksInfoController : ControllerBase
    {
        private IMediator mediator;
        public AdditionalRemarksInfoController(IMediator _mediator)
        {
            mediator = _mediator;
        }

        [HttpGet]
        public async Task<IQueryable<AdditionalRemarksInfo>> GetAll()
        {
            var data = new GetAllAdditionalRemarksInfo();
            return await mediator.Send(data);
        }

        [HttpGet("GetById/{AdditionalRemarksId}")]
        public async Task<IQueryable<AdditionalRemarksInfo>> GetFilteredByKeysAsyn(Int32 AdditionalRemarksId)
        {
            var data = new GetAdditionalRemarksInfoOnKeys(AdditionalRemarksId);
            return await mediator.Send(data);
        }

        [HttpGet("GetOnCondition/{EmployeeID}")]
        public async Task<IQueryable<AdditionalRemarksInfo>> GetOnConditionAsyn(Int32 EmployeeID)
        {
            var data = new GetAdditionalRemarksInfoOnCondition(x => x.EmployeeID == EmployeeID);
            return await mediator.Send(data);
        }

        [HttpGet("{EmployeeID}")]
        public async Task<IQueryable<AdditionalRemarksInfo>> GetByEmployeeId(Int32 EmployeeID)
        {
            var data = new GetAdditionalRemarksInfoByEmployeeId(EmployeeID);
            return await mediator.Send(data);
        }

        [HttpGet("{EmployeeID}")]
        public async Task<IQueryable<AdditionalRemarksInfo>> GetConfidentialByEmployeeId(Int32 EmployeeID)
        {
            var data = new GetConfidentialRemarksInfoByEmployeeId(EmployeeID);
            return await mediator.Send(data);
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] AdditionalRemarksInfo model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new InsertAdditionalRemarksInfo(model);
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
        public async Task<ResultViewModel> UpdateAsyn([FromBody] AdditionalRemarksInfo model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new UpdateAdditionalRemarksInfo(model);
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
        public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] AdditionalRemarksInfo model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new SaveUpdateAdditionalRemarksInfo(x => x.AdditionalRemarksId == model.AdditionalRemarksId, model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }

        [HttpDelete("{AdditionalRemarksId}")]
        public async Task<ResultViewModel> DeleteAsyn(Int32 AdditionalRemarksId)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new DeleteAdditionalRemarksInfo(AdditionalRemarksId);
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
