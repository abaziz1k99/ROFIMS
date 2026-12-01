using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.RABUnitCamp;
using Queries.RABUnitCamp;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
	[Authorize(AuthenticationSchemes = "Bearer")]
	[Route("rab/api/[controller]/[action]")]
	[ApiController]

    public class RABUnitCampController : ControllerBase
            {
            private IMediator mediator;
            public RABUnitCampController(IMediator _mediator)
            {
                mediator = _mediator;
            }
            
            [HttpGet]            
         public async Task<IQueryable<RABUnitCamp>> GetAll()
        {
            var data = new GetAllRABUnitCamp();
            return await mediator.Send(data);
        }
            
            [HttpGet("{CampId}")]
            public async Task<IQueryable<RABUnitCamp>> GetFilteredByKeysAsyn(Int32 CampId)
            {
                var data = new GetRABUnitCampOnKeys(CampId);
                return await mediator.Send(data);
            }

           [HttpGet("{CampId}")]
            public async Task<IQueryable<RABUnitCamp>> GetOnConditionAsyn(Int32 CampId)
            {
                var data = new GetRABUnitCampOnCondition(x=> x.CampId == CampId);
                return await mediator.Send(data);
            }

            [HttpPost]
            public async Task<ResultViewModel> SaveAsyn([FromBody] RABUnitCamp model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new InsertRABUnitCamp(model);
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
            public async Task<ResultViewModel> UpdateAsyn([FromBody] RABUnitCamp model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new UpdateRABUnitCamp(model);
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
            public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] RABUnitCamp model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new SaveUpdateRABUnitCamp(x=>x.CampId == model.CampId,model);
                    responses = await mediator.Send(data);
                    HttpContext.Response.StatusCode = responses.StatusCode;
                }
                catch (Exception)
                {
                    throw;
                }
                return responses;
            }

            [HttpDelete("{CampId}")]
            public async Task<ResultViewModel> DeleteAsyn(Int32 CampId)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new DeleteRABUnitCamp(CampId);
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
    
