using Commands.MedicalInfo;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Queries.MedicalInfo;
using rab.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using ViewModels;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]

    public class MedicalInfoController : ControllerBase
    {
        private IMediator mediator;
        public MedicalInfoController(IMediator _mediator)
        {
            mediator = _mediator;
        }

        [HttpGet]
        public async Task<IQueryable<MedicalInfo>> GetAll()
        {
            var data = new GetAllMedicalInfo();
            return await mediator.Send(data);
        }

        [HttpGet("{employeeId}")]
        public async Task<IQueryable<MedicalInfo>> GetByEmployeeId(Int32 employeeId)
        {
            var data = new GetMedicalInfoOnCondition(x => x.EmployeeId == employeeId);
            return await mediator.Send(data);
        }

        [HttpGet("{MedicalInfoId}/{EmployeeId}")]
        public async Task<IQueryable<MedicalInfo>> GetFilteredByKeysAsyn(Int32 MedicalInfoId, Int32 EmployeeId)
        {
            var data = new GetMedicalInfoOnKeys(MedicalInfoId, EmployeeId);
            return await mediator.Send(data);
        }

        [HttpGet("{MedicalInfoId}/{EmployeeId}")]
        public async Task<IQueryable<MedicalInfo>> GetOnConditionAsyn(Int32 MedicalInfoId, Int32 EmployeeId)
        {
            var data = new GetMedicalInfoOnCondition(x => x.MedicalInfoId == MedicalInfoId && x.EmployeeId == EmployeeId);
            return await mediator.Send(data);
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] MedicalInfo model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new InsertMedicalInfo(model);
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
        public async Task<ResultViewModel> UpdateAsyn([FromBody] MedicalInfo model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new UpdateMedicalInfo(model);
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
        public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] MedicalInfo model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new SaveUpdateMedicalInfo(x => x.MedicalInfoId == model.MedicalInfoId && x.EmployeeId == model.EmployeeId, model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }

        [HttpDelete("{MedicalInfoId}/{EmployeeId}")]
        public async Task<ResultViewModel> DeleteAsyn(Int32 MedicalInfoId, Int32 EmployeeId)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new DeleteMedicalInfo(MedicalInfoId, EmployeeId);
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

