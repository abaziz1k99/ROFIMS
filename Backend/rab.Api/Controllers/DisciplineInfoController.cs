using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.DisciplineInfo;
using Queries.DisciplineInfo;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
	[Authorize(AuthenticationSchemes = "Bearer")]
	[Route("rab/api/[controller]/[action]")]
	[ApiController]

    public class DisciplineInfoController : ControllerBase
            {
            private IMediator mediator;
            public DisciplineInfoController(IMediator _mediator)
            {
                mediator = _mediator;
            }
            
            [HttpGet]
            public async Task<IQueryable<DisciplineInfo>> GetAll()
            {
                var data = new GetAllDisciplineInfo();
                return await mediator.Send(data);
            }

            [HttpGet("{employeeId}")]
            public async Task<IQueryable<DisciplineInfo>> GetByEmployeeId(Int32 employeeId)
            {
                var data = new GetDisciplineInfoOnCondition(x => x.EmployeeId == employeeId);
                return await mediator.Send(data);
            }

            /// <summary>Gets discipline list from vw_DisciplineInfoByEmployee by EmployeeId.</summary>
            [HttpGet("{employeeId}")]
            public async Task<ActionResult<List<DisciplineInfoByEmployeeView>>> GetViewByEmployeeId(int employeeId)
            {
                var result = await mediator.Send(new Queries.DisciplineInfo.GetDisciplineInfoByEmployeeView(employeeId));
                return Ok(result);
            }

            [HttpGet("{EmployeeId}/{DisciplineId}")]
            public async Task<IQueryable<DisciplineInfo>> GetFilteredByKeysAsyn(Int32 EmployeeId,Int32 DisciplineId)
            {
                var data = new GetDisciplineInfoOnKeys(EmployeeId,DisciplineId);
                return await mediator.Send(data);
            }

           [HttpGet("{EmployeeId}/{DisciplineId}")]
            public async Task<IQueryable<DisciplineInfo>> GetOnConditionAsyn(Int32 EmployeeId,Int32 DisciplineId)
            {
                var data = new GetDisciplineInfoOnCondition(x=> x.EmployeeId == EmployeeId && x.DisciplineId == DisciplineId);
                return await mediator.Send(data);
            }

            [HttpPost]
            public async Task<ResultViewModel> SaveAsyn([FromBody] DisciplineInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new InsertDisciplineInfo(model);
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
            public async Task<ResultViewModel> UpdateAsyn([FromBody] DisciplineInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new UpdateDisciplineInfo(model);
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
            public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] DisciplineInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new SaveUpdateDisciplineInfo(x=>x.EmployeeId == model.EmployeeId && x.DisciplineId == model.DisciplineId,model);
                    responses = await mediator.Send(data);
                    HttpContext.Response.StatusCode = responses.StatusCode;
                }
                catch (Exception)
                {
                    throw;
                }
                return responses;
            }

            [HttpDelete("{EmployeeId}/{DisciplineId}")]
            public async Task<ResultViewModel> DeleteAsyn(Int32 EmployeeId,Int32 DisciplineId)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new DeleteDisciplineInfo(EmployeeId,DisciplineId);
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
    
