using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.RABUnitLocation;
using Queries.RABUnitLocation;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
	[Authorize(AuthenticationSchemes = "Bearer")]
	[Route("rab/api/[controller]/[action]")]
	[ApiController]

    public class RABUnitLocationController : ControllerBase
            {
            private IMediator mediator;
            public RABUnitLocationController(IMediator _mediator)
            {
                mediator = _mediator;
            }
            
            [HttpGet]            
         public async Task<IQueryable<RABUnitLocation>> GetAll()
        {
            var data = new GetAllRABUnitLocation();
            return await mediator.Send(data);
        }
            
            [HttpGet("{UnitLocationId}")]
            public async Task<IQueryable<RABUnitLocation>> GetFilteredByKeysAsyn(Int32 UnitLocationId)
            {
                var data = new GetRABUnitLocationOnKeys(UnitLocationId);
                return await mediator.Send(data);
            }

           [HttpGet("{UnitLocationId}")]
            public async Task<IQueryable<RABUnitLocation>> GetOnConditionAsyn(Int32 UnitLocationId)
            {
                var data = new GetRABUnitLocationOnCondition(x=> x.UnitLocationId == UnitLocationId);
                return await mediator.Send(data);
            }

            [HttpPost]
            public async Task<ResultViewModel> SaveAsyn([FromBody] RABUnitLocation model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new InsertRABUnitLocation(model);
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
            public async Task<ResultViewModel> UpdateAsyn([FromBody] RABUnitLocation model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new UpdateRABUnitLocation(model);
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
            public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] RABUnitLocation model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new SaveUpdateRABUnitLocation(x=>x.UnitLocationId == model.UnitLocationId,model);
                    responses = await mediator.Send(data);
                    HttpContext.Response.StatusCode = responses.StatusCode;
                }
                catch (Exception)
                {
                    throw;
                }
                return responses;
            }

            [HttpDelete("{UnitLocationId}")]
            public async Task<ResultViewModel> DeleteAsyn(Int32 UnitLocationId)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new DeleteRABUnitLocation(UnitLocationId);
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
    
