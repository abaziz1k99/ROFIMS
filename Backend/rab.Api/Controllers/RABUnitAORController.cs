using System;
using rab.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Commands.RABUnitAOR;
using Queries.RABUnitAOR;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class RABUnitAORController : ControllerBase
    {
        private IMediator mediator;
        public RABUnitAORController(IMediator _mediator)
        {
            mediator = _mediator;
        }

        [HttpGet]
        public async Task<IQueryable<RABUnitAOR>> GetAll()
        {
            var data = new GetAllRABUnitAOR();
            return await mediator.Send(data);
        }
            
            [HttpGet("{AORId}")]
            public async Task<IQueryable<RABUnitAOR>> GetFilteredByKeysAsyn(Int32 AORId)
            {
                var data = new GetRABUnitAOROnKeys(AORId);
                return await mediator.Send(data);
            }

        [HttpGet("{AORId}")]
        public async Task<IQueryable<RABUnitAOR>> GetOnConditionAsyn(Int32 AORId)
        {
            var data = new GetRABUnitAOROnCondition(x => x.AORId == AORId);
            return await mediator.Send(data);
        }

        [HttpGet("{upazilaId}")]
        public async Task<IActionResult> GetByUpazila(int upazilaId)
        {
            var data = await mediator.Send(new GetRABUnitAORByUpazila(upazilaId));
            var list = data?.ToList() ?? new List<RABUnitAOR>();
            return Ok(list);
        }

        [HttpGet("{rabUnitId}")]
        public async Task<IActionResult> GetByRabUnit(int rabUnitId)
        {
            var data = await mediator.Send(new GetRABUnitAORByRabUnit(rabUnitId));
            var list = data?.ToList() ?? new List<RABUnitAOR>();
            return Ok(list);
        }

        [HttpPost]
            public async Task<ResultViewModel> SaveAsyn([FromBody] RABUnitAOR model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new InsertRABUnitAOR(model);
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
            public async Task<ResultViewModel> UpdateAsyn([FromBody] RABUnitAOR model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new UpdateRABUnitAOR(model);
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
            public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] RABUnitAOR model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new SaveUpdateRABUnitAOR(x=>x.AORId == model.AORId,model);
                    responses = await mediator.Send(data);
                    HttpContext.Response.StatusCode = responses.StatusCode;
                }
                catch (Exception)
                {
                    throw;
                }
                return responses;
            }

            [HttpDelete("{AORId}")]
            public async Task<ResultViewModel> DeleteAsyn(Int32 AORId)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new DeleteRABUnitAOR(AORId);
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
