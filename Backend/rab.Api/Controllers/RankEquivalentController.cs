using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.RankEquivalent;
using Queries.RankEquivalent;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
	[Authorize(AuthenticationSchemes = "Bearer")]
	[Route("rab/api/[controller]/[action]")]
	[ApiController]

    public class RankEquivalentController : ControllerBase
            {
            private IMediator mediator;
            public RankEquivalentController(IMediator _mediator)
            {
                mediator = _mediator;
            }
            
            [HttpGet]            
         public async Task<IQueryable<RankEquivalent>> GetAll()
        {
            var data = new GetAllRankEquivalent();
            return await mediator.Send(data);
        }
            
            [HttpGet("{EquivalentNameID}/{MotherOrgRankId}")]
            public async Task<IQueryable<RankEquivalent>> GetFilteredByKeysAsyn(Int32 EquivalentNameID,Int32 MotherOrgRankId)
            {
                var data = new GetRankEquivalentOnKeys(EquivalentNameID,MotherOrgRankId);
                return await mediator.Send(data);
            }

           [HttpGet("{EquivalentNameID}/{MotherOrgRankId}")]
            public async Task<IQueryable<RankEquivalent>> GetOnConditionAsyn(Int32 EquivalentNameID,Int32 MotherOrgRankId)
            {
                var data = new GetRankEquivalentOnCondition(x=> x.EquivalentNameID == EquivalentNameID && x.MotherOrgRankId == MotherOrgRankId);
                return await mediator.Send(data);
            }

            [HttpPost]
            public async Task<ResultViewModel> SaveAsyn([FromBody] RankEquivalent model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new InsertRankEquivalent(model);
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
            public async Task<ResultViewModel> UpdateAsyn([FromBody] RankEquivalent model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new UpdateRankEquivalent(model);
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
            public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] RankEquivalent model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new SaveUpdateRankEquivalent(x=>x.EquivalentNameID == model.EquivalentNameID && x.MotherOrgRankId == model.MotherOrgRankId,model);
                    responses = await mediator.Send(data);
                    HttpContext.Response.StatusCode = responses.StatusCode;
                }
                catch (Exception)
                {
                    throw;
                }
                return responses;
            }

            [HttpDelete("{EquivalentNameID}/{MotherOrgRankId}")]
            public async Task<ResultViewModel> DeleteAsyn(Int32 EquivalentNameID,Int32 MotherOrgRankId)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new DeleteRankEquivalent(EquivalentNameID,MotherOrgRankId);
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
    
