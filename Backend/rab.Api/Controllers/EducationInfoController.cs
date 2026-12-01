using System;
using rab.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Commands.EducationInfo;
using Queries.EducationInfo;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
	[Authorize(AuthenticationSchemes = "Bearer")]
	[Route("rab/api/[controller]/[action]")]
	[ApiController]

    public class EducationInfoController : ControllerBase
            {
            private IMediator mediator;
            public EducationInfoController(IMediator _mediator)
            {
                mediator = _mediator;
            }
            
            [HttpGet]
            public async Task<IQueryable<EducationInfo>> GetAll()
            {
                var data = new GetAllEducationInfo();
                return await mediator.Send(data);
            }

            [HttpGet("{EmployeeId}")]
            public async Task<IQueryable<EducationInfo>> GetByEmployeeId(Int32 EmployeeId)
            {
                var data = new GetEducationInfoOnCondition(x => x.EmployeeId == EmployeeId);
                return await mediator.Send(data);
            }

            /// <summary>Gets education list from vw_EducationInfoByEmployee by EmployeeId.</summary>
            [HttpGet("{employeeId}")]
            public async Task<ActionResult<List<EducationInfoByEmployeeView>>> GetViewByEmployeeId(int employeeId)
            {
                var result = await mediator.Send(new GetEducationInfoByEmployeeView(employeeId));
                return Ok(result);
            }

            [HttpGet("{EmployeeId}/{EducationId}")]
            public async Task<IQueryable<EducationInfo>> GetFilteredByKeysAsyn(Int32 EmployeeId,Int32 EducationId)
            {
                var data = new GetEducationInfoOnKeys(EmployeeId,EducationId);
                return await mediator.Send(data);
            }

           [HttpGet("{EmployeeId}/{EducationId}")]
            public async Task<IQueryable<EducationInfo>> GetOnConditionAsyn(Int32 EmployeeId,Int32 EducationId)
            {
                var data = new GetEducationInfoOnCondition(x=> x.EmployeeId == EmployeeId && x.EducationId == EducationId);
                return await mediator.Send(data);
            }

            [HttpPost]
            public async Task<ResultViewModel> SaveAsyn([FromBody] EducationInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new InsertEducationInfo(model);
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
            public async Task<ResultViewModel> UpdateAsyn([FromBody] EducationInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new UpdateEducationInfo(model);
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
            public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] EducationInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new SaveUpdateEducationInfo(x=>x.EmployeeId == model.EmployeeId && x.EducationId == model.EducationId,model);
                    responses = await mediator.Send(data);
                    HttpContext.Response.StatusCode = responses.StatusCode;
                }
                catch (Exception)
                {
                    throw;
                }
                return responses;
            }

            [HttpDelete("{EmployeeId}/{EducationId}")]
            public async Task<ResultViewModel> DeleteAsyn(Int32 EmployeeId,Int32 EducationId)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new DeleteEducationInfo(EmployeeId,EducationId);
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
    
