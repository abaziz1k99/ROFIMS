using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.NoteSheetApproveInfo;
using Queries.NoteSheetApproveInfo;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
	[Authorize(AuthenticationSchemes = "Bearer")]
	[Route("rab/api/[controller]/[action]")]
	[ApiController]

    public class NoteSheetApproveInfoController : ControllerBase
            {
            private IMediator mediator;
            public NoteSheetApproveInfoController(IMediator _mediator)
            {
                mediator = _mediator;
            }
            
            [HttpGet]            
         public async Task<IQueryable<NoteSheetApproveInfo>> GetAll()
        {
            var data = new GetAllNoteSheetApproveInfo();
            return await mediator.Send(data);
        }
            
            [HttpGet("{NoteSheetApproveId}")]
            public async Task<IQueryable<NoteSheetApproveInfo>> GetFilteredByKeysAsyn(Int32 NoteSheetApproveId)
            {
                var data = new GetNoteSheetApproveInfoOnKeys(NoteSheetApproveId);
                return await mediator.Send(data);
            }

           [HttpGet("{NoteSheetApproveId}")]
            public async Task<IQueryable<NoteSheetApproveInfo>> GetOnConditionAsyn(Int32 NoteSheetApproveId)
            {
                var data = new GetNoteSheetApproveInfoOnCondition(x=> x.NoteSheetApproveId == NoteSheetApproveId);
                return await mediator.Send(data);
            }

            [HttpPost]
            public async Task<ResultViewModel> SaveAsyn([FromBody] NoteSheetApproveInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new InsertNoteSheetApproveInfo(model);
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
            public async Task<ResultViewModel> UpdateAsyn([FromBody] NoteSheetApproveInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new UpdateNoteSheetApproveInfo(model);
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
            public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] NoteSheetApproveInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new SaveUpdateNoteSheetApproveInfo(x=>x.NoteSheetApproveId == model.NoteSheetApproveId,model);
                    responses = await mediator.Send(data);
                    HttpContext.Response.StatusCode = responses.StatusCode;
                }
                catch (Exception)
                {
                    throw;
                }
                return responses;
            }

            [HttpDelete("{NoteSheetApproveId}")]
            public async Task<ResultViewModel> DeleteAsyn(Int32 NoteSheetApproveId)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new DeleteNoteSheetApproveInfo(NoteSheetApproveId);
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
    
