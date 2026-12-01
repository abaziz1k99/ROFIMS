using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.NoteSheetApproverConfig;
using Queries.NoteSheetApproverConfig;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
	[Authorize(AuthenticationSchemes = "Bearer")]
	[Route("rab/api/[controller]/[action]")]
	[ApiController]

    public class NoteSheetApproverConfigController : ControllerBase
            {
            private IMediator mediator;
            public NoteSheetApproverConfigController(IMediator _mediator)
            {
                mediator = _mediator;
            }

            [HttpGet]
         public async Task<IQueryable<NoteSheetApproverConfig>> GetAll()
        {
            var data = new GetAllNoteSheetApproverConfig();
            return await mediator.Send(data);
        }

            [HttpGet("{ConfigId}")]
            public async Task<IQueryable<NoteSheetApproverConfig>> GetFilteredByKeysAsyn(Int32 ConfigId)
            {
                var data = new GetNoteSheetApproverConfigOnKeys(ConfigId);
                return await mediator.Send(data);
            }

            [HttpGet("{noteSheetType}")]
            public async Task<IQueryable<NoteSheetApproverConfig>> GetByNoteSheetType(string noteSheetType)
            {
                var data = new GetNoteSheetApproverConfigOnCondition(x => x.NoteSheetType == noteSheetType && x.Status);
                return await mediator.Send(data);
            }

            [HttpPost]
            public async Task<ResultViewModel> SaveAsyn([FromBody] NoteSheetApproverConfig model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new InsertNoteSheetApproverConfig(model);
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
            public async Task<ResultViewModel> UpdateAsyn([FromBody] NoteSheetApproverConfig model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new UpdateNoteSheetApproverConfig(model);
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
            public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] NoteSheetApproverConfig model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new SaveUpdateNoteSheetApproverConfig(x=>x.ConfigId == model.ConfigId, model);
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
                    var data = new DeleteNoteSheetApproverConfig(ConfigId);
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
