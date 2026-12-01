using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.CorpsOffice;
using Queries.CorpsOffice;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class CorpsOfficeController : ControllerBase
    {
        private IMediator mediator;
        public CorpsOfficeController(IMediator _mediator)
        {
            mediator = _mediator;
        }

        [HttpGet]
        public async Task<IQueryable<CorpsOffice>> GetAll()
        {
            var data = new GetAllCorpsOffice();
            return await mediator.Send(data);
        }

        [HttpGet("{CorpsOfficeId}")]
        public async Task<IQueryable<CorpsOffice>> GetFilteredByKeysAsyn(Int32 CorpsOfficeId)
        {
            var data = new GetCorpsOfficeOnKeys(CorpsOfficeId);
            return await mediator.Send(data);
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] CorpsOffice model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new InsertCorpsOffice(model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }

        [HttpPut]
        public async Task<ResultViewModel> UpdateAsyn([FromBody] CorpsOffice model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new UpdateCorpsOffice(model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }

        [HttpDelete("{CorpsOfficeId}")]
        public async Task<ResultViewModel> DeleteAsyn(Int32 CorpsOfficeId)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new DeleteCorpsOffice(CorpsOfficeId);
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
