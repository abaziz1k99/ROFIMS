using System;
using rab.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Commands.ForeignVisitInfo;
using Queries.ForeignVisitInfo;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
	[Authorize(AuthenticationSchemes = "Bearer")]
	[Route("rab/api/[controller]/[action]")]
	[ApiController]

    public class ForeignVisitInfoController : ControllerBase
            {
            private IMediator mediator;
            public ForeignVisitInfoController(IMediator _mediator)
            {
                mediator = _mediator;
            }
            
            [HttpGet]
            public async Task<IQueryable<ForeignVisitInfo>> GetAll()
            {
                var data = new GetAllForeignVisitInfo();
                return await mediator.Send(data);
            }

            [HttpGet("{employeeId}")]
            public async Task<IQueryable<ForeignVisitInfo>> GetByEmployeeId(Int32 employeeId)
            {
                var data = new GetForeignVisitInfoOnCondition(x => x.EmployeeId == employeeId);
                return await mediator.Send(data);
            }

            /// <summary>Gets foreign visit list from vw_ForeignVisitInfoByEmployee by employeeId.</summary>
            [HttpGet("{employeeId}")]
            public async Task<ActionResult<List<ForeignVisitInfoByEmployeeView>>> GetViewByEmployeeId(int employeeId)
            {
                var result = await mediator.Send(new GetForeignVisitInfoByEmployeeView(employeeId));
                return Ok(result);
            }

            [HttpGet("{EmployeeId}/{ForeignVisitId}")]
            public async Task<IQueryable<ForeignVisitInfo>> GetFilteredByKeysAsyn(Int32 EmployeeId,Int32 ForeignVisitId)
            {
                var data = new GetForeignVisitInfoOnKeys(EmployeeId,ForeignVisitId);
                return await mediator.Send(data);
            }

           [HttpGet("{EmployeeId}/{ForeignVisitId}")]
            public async Task<IQueryable<ForeignVisitInfo>> GetOnConditionAsyn(Int32 EmployeeId,Int32 ForeignVisitId)
            {
                var data = new GetForeignVisitInfoOnCondition(x=> x.EmployeeId == EmployeeId && x.ForeignVisitId == ForeignVisitId);
                return await mediator.Send(data);
            }

            [HttpPost]
            public async Task<ResultViewModel> SaveAsyn([FromBody] ForeignVisitInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new InsertForeignVisitInfo(model);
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
            public async Task<ResultViewModel> UpdateAsyn([FromBody] ForeignVisitInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new UpdateForeignVisitInfo(model);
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
            public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] ForeignVisitInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new SaveUpdateForeignVisitInfo(x=>x.EmployeeId == model.EmployeeId && x.ForeignVisitId == model.ForeignVisitId,model);
                    responses = await mediator.Send(data);
                    HttpContext.Response.StatusCode = responses.StatusCode;
                }
                catch (Exception)
                {
                    throw;
                }
                return responses;
            }

            [HttpDelete("{EmployeeId}/{ForeignVisitId}")]
            public async Task<ResultViewModel> DeleteAsyn(Int32 EmployeeId,Int32 ForeignVisitId)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new DeleteForeignVisitInfo(EmployeeId,ForeignVisitId);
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
    
