using Commands.FamilyInfo;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Queries.FamilyInfo;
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

    public class FamilyInfoController : ControllerBase
    {
        private IMediator mediator;
        public FamilyInfoController(IMediator _mediator)
        {
            mediator = _mediator;
        }

        [HttpGet]
        public async Task<IQueryable<FamilyInfo>> GetAll()
        {
            var data = new GetAllFamilyInfo();
            return await mediator.Send(data);
        }
        [HttpGet("{EmployeeId}/{FMID}")]
        public async Task<IQueryable<FamilyInfo>> GetFilteredByKeysAsyn(Int32 EmployeeId, Int32 FMID)
        {
            var data = new GetFamilyInfoOnKeys(EmployeeId, FMID);
            return await mediator.Send(data);
        }
        [HttpGet("{EmployeeId}/{FMID}")]
        public async Task<IQueryable<FamilyInfo>> GetOnConditionAsyn(Int32 EmployeeId, Int32 FMID)
        {
            var data = new GetFamilyInfoOnCondition(x => x.EmployeeId == EmployeeId && x.FMID == FMID);
            return await mediator.Send(data);
        }

        [HttpGet("{EmployeeId}")]
        public async Task<IQueryable<FamilyInfo>> GetByEmployeeId(Int32 EmployeeId)
        {
            var data = new GetFamilyInfoOnCondition(x => x.EmployeeId == EmployeeId);
            return await mediator.Send(data);
        }

        /// <summary>
        /// Gets family information from vw_FamilyInfoByEmployee (Ser, Name, Relation, DateOfBirth, Occupation, MobileNo). Route: FamilyInfo/GetFamilyInfoByEmployeeView/{employeeId}.
        /// </summary>
        [HttpGet("{employeeId}")]
        public async Task<ActionResult<List<FamilyInfoByEmployeeView>>> GetFamilyInfoByEmployeeView(int employeeId)
        {
            var result = await mediator.Send(new GetFamilyInfoByEmployeeView(employeeId));
            return Ok(result);
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] FamilyInfo model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new InsertFamilyInfo(model);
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
        public async Task<ResultViewModel> UpdateAsyn([FromBody] FamilyInfo model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new UpdateFamilyInfo(model);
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
        public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] FamilyInfo model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new SaveUpdateFamilyInfo(x => x.EmployeeId == model.EmployeeId && x.FMID == model.FMID, model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }

        [HttpDelete("{EmployeeId}/{FMID}")]
        public async Task<ResultViewModel> DeleteAsyn(Int32 EmployeeId, Int32 FMID)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new DeleteFamilyInfo(EmployeeId, FMID);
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

