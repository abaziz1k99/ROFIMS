using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.ForeignVisitFamilyInfo;
using Queries.ForeignVisitFamilyInfo;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
	[Authorize(AuthenticationSchemes = "Bearer")]
	[Route("rab/api/[controller]/[action]")]
	[ApiController]

    public class ForeignVisitFamilyInfoController : ControllerBase
            {
            private IMediator mediator;
            public ForeignVisitFamilyInfoController(IMediator _mediator)
            {
                mediator = _mediator;
            }
            
            [HttpGet]            
         public async Task<IQueryable<ForeignVisitFamilyInfo>> GetAll()
        {
            var data = new GetAllForeignVisitFamilyInfo();
            return await mediator.Send(data);
        }
            
            [HttpGet("{EmployeeId}/{ForeignVisitFamilyId}")]
            public async Task<IQueryable<ForeignVisitFamilyInfo>> GetFilteredByKeysAsyn(Int32 EmployeeId,Int32 ForeignVisitFamilyId)
            {
                var data = new GetForeignVisitFamilyInfoOnKeys(EmployeeId,ForeignVisitFamilyId);
                return await mediator.Send(data);
            }

           [HttpGet("{EmployeeId}/{ForeignVisitFamilyId}")]
            public async Task<IQueryable<ForeignVisitFamilyInfo>> GetOnConditionAsyn(Int32 EmployeeId,Int32 ForeignVisitFamilyId)
            {
                var data = new GetForeignVisitFamilyInfoOnCondition(x=> x.EmployeeId == EmployeeId && x.ForeignVisitFamilyId == ForeignVisitFamilyId);
                return await mediator.Send(data);
            }

            [HttpPost]
            public async Task<ResultViewModel> SaveAsyn([FromBody] ForeignVisitFamilyInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new InsertForeignVisitFamilyInfo(model);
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
            public async Task<ResultViewModel> UpdateAsyn([FromBody] ForeignVisitFamilyInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new UpdateForeignVisitFamilyInfo(model);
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
            public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] ForeignVisitFamilyInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new SaveUpdateForeignVisitFamilyInfo(x=>x.EmployeeId == model.EmployeeId && x.ForeignVisitFamilyId == model.ForeignVisitFamilyId,model);
                    responses = await mediator.Send(data);
                    HttpContext.Response.StatusCode = responses.StatusCode;
                }
                catch (Exception)
                {
                    throw;
                }
                return responses;
            }

            [HttpDelete("{EmployeeId}/{ForeignVisitFamilyId}")]
            public async Task<ResultViewModel> DeleteAsyn(Int32 EmployeeId,Int32 ForeignVisitFamilyId)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new DeleteForeignVisitFamilyInfo(EmployeeId,ForeignVisitFamilyId);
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
    
