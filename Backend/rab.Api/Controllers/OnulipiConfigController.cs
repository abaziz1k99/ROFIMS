using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.OnulipiConfig;
using Queries.OnulipiConfig;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
	[Authorize(AuthenticationSchemes = "Bearer")]
	[Route("rab/api/[controller]/[action]")]
	[ApiController]

    public class OnulipiConfigController : ControllerBase
            {
            private IMediator mediator;
            public OnulipiConfigController(IMediator _mediator)
            {
                mediator = _mediator;
            }

            [HttpGet]
         public async Task<IQueryable<OnulipiConfig>> GetAll()
        {
            var data = new GetAllOnulipiConfig();
            return await mediator.Send(data);
        }

            [HttpGet("{postingType}")]
            public async Task<IQueryable<OnulipiConfig>> GetByPostingType(string postingType)
            {
                var data = new GetOnulipiConfigByPostingType(postingType);
                return await mediator.Send(data);
            }

            [HttpGet("{ConfigId}")]
            public async Task<IQueryable<OnulipiConfig>> GetFilteredByKeysAsyn(Int32 ConfigId)
            {
                var data = new GetOnulipiConfigOnKeys(ConfigId);
                return await mediator.Send(data);
            }

            [HttpPost]
            public async Task<ResultViewModel> SaveAsyn([FromBody] OnulipiConfig model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new InsertOnulipiConfig(model);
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
            public async Task<ResultViewModel> UpdateAsyn([FromBody] OnulipiConfig model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new UpdateOnulipiConfig(model);
                    responses = await mediator.Send(data);
                    HttpContext.Response.StatusCode = responses.StatusCode;
                }
                catch (Exception)
                {
                    throw;
                }
                return responses;
            }

            [HttpDelete("{ConfigId}")]
            public async Task<ResultViewModel> DeleteAsyn(Int32 ConfigId)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new DeleteOnulipiConfig(ConfigId);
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
