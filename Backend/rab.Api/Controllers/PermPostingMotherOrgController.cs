using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.PermPostingMotherOrg;
using Queries.PermPostingMotherOrg;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
	[Authorize(AuthenticationSchemes = "Bearer")]
	[Route("rab/api/[controller]/[action]")]
	[ApiController]

    public class PermPostingMotherOrgController : ControllerBase
            {
            private IMediator mediator;
            public PermPostingMotherOrgController(IMediator _mediator)
            {
                mediator = _mediator;
            }
            
            [HttpGet]            
         public async Task<IQueryable<PermPostingMotherOrg>> GetAll()
        {
            var data = new GetAllPermPostingMotherOrg();
            return await mediator.Send(data);
        }
            
            [HttpGet("{PermPostingId}/{EmployeeId}")]
            public async Task<IQueryable<PermPostingMotherOrg>> GetFilteredByKeysAsyn(Int32 PermPostingId,Int32 EmployeeId)
            {
                var data = new GetPermPostingMotherOrgOnKeys(PermPostingId,EmployeeId);
                return await mediator.Send(data);
            }

           [HttpGet("{PermPostingId}/{EmployeeId}")]
            public async Task<IQueryable<PermPostingMotherOrg>> GetOnConditionAsyn(Int32 PermPostingId,Int32 EmployeeId)
            {
                var data = new GetPermPostingMotherOrgOnCondition(x=> x.PermPostingId == PermPostingId && x.EmployeeId == EmployeeId);
                return await mediator.Send(data);
            }

            [HttpPost]
            public async Task<ResultViewModel> SaveAsyn([FromBody] PermPostingMotherOrg model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new InsertPermPostingMotherOrg(model);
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
            public async Task<ResultViewModel> UpdateAsyn([FromBody] PermPostingMotherOrg model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new UpdatePermPostingMotherOrg(model);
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
            public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] PermPostingMotherOrg model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new SaveUpdatePermPostingMotherOrg(x=>x.PermPostingId == model.PermPostingId && x.EmployeeId == model.EmployeeId,model);
                    responses = await mediator.Send(data);
                    HttpContext.Response.StatusCode = responses.StatusCode;
                }
                catch (Exception)
                {
                    throw;
                }
                return responses;
            }

            [HttpDelete("{PermPostingId}/{EmployeeId}")]
            public async Task<ResultViewModel> DeleteAsyn(Int32 PermPostingId,Int32 EmployeeId)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new DeletePermPostingMotherOrg(PermPostingId,EmployeeId);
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
    
