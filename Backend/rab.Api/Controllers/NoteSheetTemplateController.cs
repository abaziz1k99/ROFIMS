using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.NoteSheetTemplate;
using Queries.NoteSheetTemplate;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class NoteSheetTemplateController : ControllerBase
    {
        private IMediator mediator;
        public NoteSheetTemplateController(IMediator _mediator)
        {
            mediator = _mediator;
        }

        [HttpGet]
        public async Task<IQueryable<NoteSheetTemplate>> GetAll()
        {
            var data = new GetAllNoteSheetTemplate();
            return await mediator.Send(data);
        }

        [HttpGet("{NoteSheetTemplateId}")]
        public async Task<IQueryable<NoteSheetTemplate>> GetFilteredByKeysAsyn(Int32 NoteSheetTemplateId)
        {
            var data = new GetNoteSheetTemplateOnKeys(NoteSheetTemplateId);
            return await mediator.Send(data);
        }

        [HttpGet("{NoteSheetTemplateId}")]
        public async Task<IQueryable<NoteSheetTemplate>> GetOnConditionAsyn(Int32 NoteSheetTemplateId)
        {
            var data = new GetNoteSheetTemplateOnCondition(x => x.NoteSheetTemplateId == NoteSheetTemplateId);
            return await mediator.Send(data);
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] NoteSheetTemplate model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new InsertNoteSheetTemplate(model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception) { throw; }
            return responses;
        }

        [HttpPut]
        public async Task<ResultViewModel> UpdateAsyn([FromBody] NoteSheetTemplate model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new UpdateNoteSheetTemplate(model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception) { throw; }
            return responses;
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] NoteSheetTemplate model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new SaveUpdateNoteSheetTemplate(x => x.NoteSheetTemplateId == model.NoteSheetTemplateId, model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception) { throw; }
            return responses;
        }

        [HttpDelete("{NoteSheetTemplateId}")]
        public async Task<ResultViewModel> DeleteAsyn(Int32 NoteSheetTemplateId)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new DeleteNoteSheetTemplate(NoteSheetTemplateId);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception) { throw; }
            return responses;
        }
    }
}
