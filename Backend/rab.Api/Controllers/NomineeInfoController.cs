using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.NomineeInfo;
using Queries.NomineeInfo;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
	[Authorize(AuthenticationSchemes = "Bearer")]
	[Route("rab/api/[controller]/[action]")]
	[ApiController]

    public class NomineeInfoController : ControllerBase
            {
            private IMediator mediator;
            public NomineeInfoController(IMediator _mediator)
            {
                mediator = _mediator;
            }
            
            [HttpGet]            
         public async Task<IQueryable<NomineeInfo>> GetAll()
        {
            var data = new GetAllNomineeInfo();
            return await mediator.Send(data);
        }
            
            [HttpGet("{EmployeeID}/{FMID}")]
            public async Task<IQueryable<NomineeInfo>> GetFilteredByKeysAsyn(Int32 EmployeeID,Int32 FMID)
            {
                var data = new GetNomineeInfoOnKeys(EmployeeID,FMID);
                return await mediator.Send(data);
            }

           [HttpGet("{EmployeeID}/{FMID}")]
            public async Task<IQueryable<NomineeInfo>> GetOnConditionAsyn(Int32 EmployeeID,Int32 FMID)
            {
                var data = new GetNomineeInfoOnCondition(x=> x.EmployeeID == EmployeeID && x.FMID == FMID);
                return await mediator.Send(data);
            }

            [HttpGet("{EmployeeID}")]
            public async Task<IQueryable<NomineeInfo>> GetByEmployeeId(Int32 EmployeeID)
            {
                var data = new GetNomineeInfoOnCondition(x => x.EmployeeID == EmployeeID);
                return await mediator.Send(data);
            }

            [HttpPost]
            public async Task<ResultViewModel> SaveAsyn([FromBody] NomineeInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new InsertNomineeInfo(model);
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
            public async Task<ResultViewModel> UpdateAsyn([FromBody] NomineeInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new UpdateNomineeInfo(model);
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
            public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] NomineeInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new SaveUpdateNomineeInfo(x=>x.EmployeeID == model.EmployeeID && x.FMID == model.FMID,model);
                    responses = await mediator.Send(data);
                    HttpContext.Response.StatusCode = responses.StatusCode;
                }
                catch (Exception)
                {
                    throw;
                }
                return responses;
            }

            [HttpDelete("{EmployeeID}/{FMID}")]
            public async Task<ResultViewModel> DeleteAsyn(Int32 EmployeeID,Int32 FMID)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new DeleteNomineeInfo(EmployeeID,FMID);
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
    
