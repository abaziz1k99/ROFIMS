using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.LeaveInfo;
using Queries.LeaveInfo;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
	[Authorize(AuthenticationSchemes = "Bearer")]
	[Route("rab/api/[controller]/[action]")]
	[ApiController]

    public class LeaveInfoController : ControllerBase
            {
            private IMediator mediator;
            public LeaveInfoController(IMediator _mediator)
            {
                mediator = _mediator;
            }
            
            [HttpGet]            
         public async Task<IQueryable<LeaveInfo>> GetAll()
        {
            var data = new GetAllLeaveInfo();
            return await mediator.Send(data);
        }

            [HttpGet("{EmployeeId}")]
            public async Task<IQueryable<LeaveInfo>> GetByEmployeeId(Int32 EmployeeId)
            {
                var data = new GetLeaveInfoOnCondition(x => x.EmployeeId == EmployeeId);
                return await mediator.Send(data);
            }

            /// <summary>Gets leave list from vw_LeaveInfoByEmployee by EmployeeId.</summary>
            [HttpGet("ViewByEmployeeId/{employeeId}")]
            public async Task<ActionResult<List<LeaveInfoByEmployeeView>>> GetViewByEmployeeId(int employeeId)
            {
                var result = await mediator.Send(new Queries.LeaveInfo.GetLeaveInfoByEmployeeView(employeeId));
                return Ok(result);
            }

            /// <summary>Gets leave list for the given employee and year (current year leave).</summary>
            [HttpGet("{employeeId}/{year}")]
            public async Task<ActionResult<List<LeaveInfoByEmployeeView>>> GetViewByEmployeeIdAndYear(int employeeId, int year)
            {
                var result = await mediator.Send(new Queries.LeaveInfo.GetLeaveInfoByEmployeeViewAndYear(employeeId, year));
                return Ok(result);
            }

            /// <summary>Gets leave summary (Type of Leave, Count) for the given employee and year (e.g. previous year).</summary>
            [HttpGet("{employeeId}/{year}")]
            public async Task<ActionResult<List<LeaveInfoSummaryItem>>> GetSummaryByEmployeeAndYear(int employeeId, int year)
            {
                var result = await mediator.Send(new Queries.LeaveInfo.GetLeaveInfoSummaryByEmployeeAndYear(employeeId, year));
                return Ok(result);
            }

            [HttpGet("{EmployeeId}/{LeaveId}")]
            public async Task<IQueryable<LeaveInfo>> GetFilteredByKeysAsyn(Int32 EmployeeId,Int32 LeaveId)
            {
                var data = new GetLeaveInfoOnKeys(EmployeeId,LeaveId);
                return await mediator.Send(data);
            }

           [HttpGet("{EmployeeId}/{LeaveId}")]
            public async Task<IQueryable<LeaveInfo>> GetOnConditionAsyn(Int32 EmployeeId,Int32 LeaveId)
            {
                var data = new GetLeaveInfoOnCondition(x=> x.EmployeeId == EmployeeId && x.LeaveId == LeaveId);
                return await mediator.Send(data);
            }

            [HttpPost]
            public async Task<ResultViewModel> SaveAsyn([FromBody] LeaveInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new InsertLeaveInfo(model);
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
            public async Task<ResultViewModel> UpdateAsyn([FromBody] LeaveInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new UpdateLeaveInfo(model);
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
            public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] LeaveInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new SaveUpdateLeaveInfo(x=>x.EmployeeId == model.EmployeeId && x.LeaveId == model.LeaveId,model);
                    responses = await mediator.Send(data);
                    HttpContext.Response.StatusCode = responses.StatusCode;
                }
                catch (Exception)
                {
                    throw;
                }
                return responses;
            }

            [HttpDelete("{EmployeeId}/{LeaveId}")]
            public async Task<ResultViewModel> DeleteAsyn(Int32 EmployeeId,Int32 LeaveId)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new DeleteLeaveInfo(EmployeeId,LeaveId);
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
    
