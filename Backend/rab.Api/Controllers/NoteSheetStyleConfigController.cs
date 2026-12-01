using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Commands.NoteSheetStyleConfig;
using Queries.NoteSheetStyleConfig;
using rab.Models;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
	[Authorize(AuthenticationSchemes = "Bearer")]
	[Route("rab/api/[controller]/[action]")]
	[ApiController]
	public class NoteSheetStyleConfigController : ControllerBase
	{
		private readonly IMediator _mediator;

		public NoteSheetStyleConfigController(IMediator mediator)
		{
			_mediator = mediator;
		}

		private string GetCurrentUserId()
		{
			return User?.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/userdata")?.Value
				?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
				?? User?.FindFirst("sub")?.Value
				?? User?.FindFirst("Id")?.Value
				?? User?.Identity?.Name
				?? "";
		}

		[HttpGet]
		public async Task<IQueryable<NoteSheetStyleConfig>> GetAll()
		{
			return await _mediator.Send(new GetAllNoteSheetStyleConfig());
		}

		/// <summary>Style that applies to the note sheet (noteSheetId) or, without it, the type default.</summary>
		[HttpGet("{noteSheetType}")]
		public async Task<NoteSheetStyleConfig> GetByType(string noteSheetType, [FromQuery] int? noteSheetId = null)
		{
			return await _mediator.Send(new GetNoteSheetStyleConfigByType(noteSheetType, noteSheetId));
		}

		/// <summary>Saves for model.NoteSheetId, or as the type default when it is empty.</summary>
		[HttpPost]
		public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] NoteSheetStyleConfig model)
		{
			var responses = await _mediator.Send(new SaveUpdateNoteSheetStyleConfig(model, GetCurrentUserId()));
			HttpContext.Response.StatusCode = responses.StatusCode;
			return responses;
		}

		/// <summary>Removes the note sheet's own style (noteSheetId) or, without it, the type default.</summary>
		[HttpDelete("{noteSheetType}")]
		public async Task<ResultViewModel> DeleteAsyn(string noteSheetType, [FromQuery] int? noteSheetId = null)
		{
			var responses = await _mediator.Send(new DeleteNoteSheetStyleConfig(noteSheetType, noteSheetId));
			HttpContext.Response.StatusCode = responses.StatusCode;
			return responses;
		}
	}
}
