using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.RabIdSerial;
using Queries.RabIdSerial;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
	[Authorize(AuthenticationSchemes = "Bearer")]
	[Route("rab/api/[controller]/[action]")]
	[ApiController]

    public class RabIdSerialController : ControllerBase
            {
            private IMediator mediator;
            public RabIdSerialController(IMediator _mediator)
            {
                mediator = _mediator;
            }
            
            [HttpGet]            
         public async Task<IQueryable<RabIdSerial>> GetAll()
        {
            var data = new GetAllRabIdSerial();
            return await mediator.Send(data);
        }
            
            [HttpGet("{RabIdSerialId}")]
            public async Task<IQueryable<RabIdSerial>> GetFilteredByKeysAsyn(Int32 RabIdSerialId)
            {
                var data = new GetRabIdSerialOnKeys(RabIdSerialId);
                return await mediator.Send(data);
            }

           [HttpGet("{RabIdSerialId}")]
            public async Task<IQueryable<RabIdSerial>> GetOnConditionAsyn(Int32 RabIdSerialId)
            {
                var data = new GetRabIdSerialOnCondition(x=> x.RabIdSerialId == RabIdSerialId);
                return await mediator.Send(data);
            }

            [HttpPost]
            public async Task<ResultViewModel> SaveAsyn([FromBody] RabIdSerial model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new InsertRabIdSerial(model);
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
            public async Task<ResultViewModel> UpdateAsyn([FromBody] RabIdSerial model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new UpdateRabIdSerial(model);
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
            public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] RabIdSerial model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new SaveUpdateRabIdSerial(x=>x.RabIdSerialId == model.RabIdSerialId,model);
                    responses = await mediator.Send(data);
                    HttpContext.Response.StatusCode = responses.StatusCode;
                }
                catch (Exception)
                {
                    throw;
                }
                return responses;
            }

            [HttpDelete("{RabIdSerialId}")]
            public async Task<ResultViewModel> DeleteAsyn(Int32 RabIdSerialId)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new DeleteRabIdSerial(RabIdSerialId);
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
    
