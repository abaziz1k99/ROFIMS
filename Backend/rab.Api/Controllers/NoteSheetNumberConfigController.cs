using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.NoteSheetNumberConfig;
using Queries.NoteSheetNumberConfig;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
	[Authorize(AuthenticationSchemes = "Bearer")]
	[Route("rab/api/[controller]/[action]")]
	[ApiController]

    public class NoteSheetNumberConfigController : ControllerBase
            {
            private IMediator mediator;
            public NoteSheetNumberConfigController(IMediator _mediator)
            {
                mediator = _mediator;
            }

            [HttpGet]
         public async Task<IQueryable<NoteSheetNumberConfig>> GetAll()
        {
            var data = new GetAllNoteSheetNumberConfig();
            return await mediator.Send(data);
        }

            [HttpGet("{ConfigId}")]
            public async Task<IQueryable<NoteSheetNumberConfig>> GetFilteredByKeysAsyn(Int32 ConfigId)
            {
                var data = new GetNoteSheetNumberConfigOnKeys(ConfigId);
                return await mediator.Send(data);
            }

            [HttpPost]
            public async Task<ResultViewModel> SaveAsyn([FromBody] NoteSheetNumberConfig model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new InsertNoteSheetNumberConfig(model);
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
            public async Task<ResultViewModel> UpdateAsyn([FromBody] NoteSheetNumberConfig model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new UpdateNoteSheetNumberConfig(model);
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
            public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] NoteSheetNumberConfig model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new SaveUpdateNoteSheetNumberConfig(x=>x.ConfigId == model.ConfigId, model);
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
                    var data = new DeleteNoteSheetNumberConfig(ConfigId);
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
