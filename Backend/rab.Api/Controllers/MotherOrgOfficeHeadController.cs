using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.MotherOrgOfficeHead;
using Queries.MotherOrgOfficeHead;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
	[Authorize(AuthenticationSchemes = "Bearer")]
	[Route("rab/api/[controller]/[action]")]
	[ApiController]

	public class MotherOrgOfficeHeadController : ControllerBase
	{
		private IMediator mediator;
		public MotherOrgOfficeHeadController(IMediator _mediator)
		{
			mediator = _mediator;
		}

		[HttpGet]
		public async Task<IQueryable<MotherOrgOfficeHead>> GetAll()
		{
			var data = new GetAllMotherOrgOfficeHead();
			return await mediator.Send(data);
		}

		[HttpGet("{motherOrgId}")]
		public async Task<IQueryable<MotherOrgOfficeHead>> GetByMotherOrgId(int motherOrgId)
		{
			var data = new GetMotherOrgOfficeHeadOnCondition(x => x.MotherOrgId == motherOrgId);
			return await mediator.Send(data);
		}

		[HttpPost]
		public async Task<ResultViewModel> SaveAsyn([FromBody] MotherOrgOfficeHead model)
		{
			ResultViewModel responses = new ResultViewModel();
			try
			{
				var data = new InsertMotherOrgOfficeHead(model);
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
		public async Task<ResultViewModel> UpdateAsyn([FromBody] MotherOrgOfficeHead model)
		{
			ResultViewModel responses = new ResultViewModel();
			try
			{
				var data = new UpdateMotherOrgOfficeHead(model);
				responses = await mediator.Send(data);
				HttpContext.Response.StatusCode = responses.StatusCode;
			}
			catch (Exception)
			{
				throw;
			}
			return responses;
		}

		[HttpDelete("{orgHeadId}")]
		public async Task<ResultViewModel> DeleteAsyn(int orgHeadId)
		{
			ResultViewModel responses = new ResultViewModel();
			try
			{
				var data = new DeleteMotherOrgOfficeHead(orgHeadId);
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
