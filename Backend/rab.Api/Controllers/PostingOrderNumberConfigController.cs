using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.PostingOrderNumberConfig;
using Queries.PostingOrderNumberConfig;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
	[Authorize(AuthenticationSchemes = "Bearer")]
	[Route("rab/api/[controller]/[action]")]
	[ApiController]

    public class PostingOrderNumberConfigController : ControllerBase
            {
            private IMediator mediator;
            public PostingOrderNumberConfigController(IMediator _mediator)
            {
                mediator = _mediator;
            }

            [HttpGet]
         public async Task<IQueryable<PostingOrderNumberConfig>> GetAll()
        {
            var data = new GetAllPostingOrderNumberConfig();
            return await mediator.Send(data);
        }

            [HttpGet("{ConfigId}")]
            public async Task<IQueryable<PostingOrderNumberConfig>> GetFilteredByKeysAsyn(Int32 ConfigId)
            {
                var data = new GetPostingOrderNumberConfigOnKeys(ConfigId);
                return await mediator.Send(data);
            }

            [HttpPost]
            public async Task<ResultViewModel> SaveAsyn([FromBody] PostingOrderNumberConfig model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new InsertPostingOrderNumberConfig(model);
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
            public async Task<ResultViewModel> UpdateAsyn([FromBody] PostingOrderNumberConfig model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new UpdatePostingOrderNumberConfig(model);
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
            public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] PostingOrderNumberConfig model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new SaveUpdatePostingOrderNumberConfig(x=>x.ConfigId == model.ConfigId, model);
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
                    var data = new DeletePostingOrderNumberConfig(ConfigId);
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
