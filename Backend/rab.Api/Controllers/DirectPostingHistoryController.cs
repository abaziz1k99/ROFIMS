using Commands.DirectPostingHistory;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Queries.DirectPostingHistory;
using rab.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using ViewModels;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class DirectPostingHistoryController : ControllerBase
    {
        private IMediator mediator;
        public DirectPostingHistoryController(IMediator _mediator)
        {
            mediator = _mediator;
        }

        [HttpGet]
        public async Task<IQueryable<DirectPostingHistory>> GetAll()
        {
            var data = new GetAllDirectPostingHistory();
            return await mediator.Send(data);
        }

        [HttpGet("{EmployeeID}")]
        public async Task<IQueryable<DirectPostingHistory>> GetByEmployeeId(Int32 EmployeeID)
        {
            var data = new GetDirectPostingHistoryOnCondition(x => x.EmployeeID == EmployeeID);
            return await mediator.Send(data);
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] DirectPostingHistory model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new InsertDirectPostingHistory(model);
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
