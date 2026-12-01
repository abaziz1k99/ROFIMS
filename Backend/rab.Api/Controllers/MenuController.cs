using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.Menu;
using Queries.Menu;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]

    public class MenuController : ControllerBase
    {
        private IMediator mediator;
        public MenuController(IMediator _mediator)
        {
            mediator = _mediator;
        }

        [HttpGet]
        public async Task<IQueryable<Menu>> GetAll()
        {
            var data = new GetAllMenu();
            return await mediator.Send(data);
        }

        [HttpGet("{Id}")]
        public async Task<IQueryable<Menu>> GetFilteredByKeysAsyn(Int32 Id)
        {
            var data = new GetMenuOnKeys(Id);
            return await mediator.Send(data);
        }

        [HttpGet]
        public async Task<IQueryable<Menu>> GetRootMenus()
        {
            var allData = await mediator.Send(new GetAllMenu());
            return allData.Where(x => x.ParentMenuId == null).OrderBy(x => x.SortOrder);
        }

        [HttpGet("{parentMenuId}")]
        public async Task<IQueryable<Menu>> GetByParentId(Int32 parentMenuId)
        {
            var allData = await mediator.Send(new GetAllMenu());
            return allData.Where(x => x.ParentMenuId == parentMenuId).OrderBy(x => x.SortOrder);
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] Menu model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new InsertMenu(model);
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
        public async Task<ResultViewModel> UpdateAsyn([FromBody] Menu model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new UpdateMenu(model);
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
        public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] Menu model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new SaveUpdateMenu(x => x.Id == model.Id, model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }

        [HttpDelete("{Id}")]
        public async Task<ResultViewModel> DeleteAsyn(Int32 Id)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new DeleteMenu(Id);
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
