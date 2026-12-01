using System;
using rab.Models;
using System.Linq;
using System.Threading.Tasks;
using Commands.BankBranch;
using Queries.BankBranch;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class BankBranchController : ControllerBase
    {
        private IMediator mediator;
        public BankBranchController(IMediator _mediator)
        {
            mediator = _mediator;
        }

        [HttpGet]
        public async Task<IQueryable<BankBranch>> GetAll()
        {
            var data = new GetAllBankBranch();
            return await mediator.Send(data);
        }

        /// <summary>Server-side pagination: returns page of all branches and total page/row info.</summary>
        [HttpPost]
        public async Task<IActionResult> GetAllPaginated([FromBody] Pagination pagination)
        {
            var data = new GetAllPaginatedBankBranch(pagination);
            var datalist = await mediator.Send(data);
            var pages = new Pages { TotalPages = Paging.pages, Rows = Paging.rows };
            return Ok(new { datalist, pages });
        }

        /// <summary>Paginated list filtered by BankId.</summary>
        [HttpGet]
        public async Task<IActionResult> GetPaginatedByBankId([FromQuery] int bankId, [FromQuery] Pagination pg)
        {
            var data = new GetPaginatedBankBranchOnCondition(x => x.BankId == bankId, pg);
            var datalist = await mediator.Send(data);
            var pages = new Pages { TotalPages = Paging.pages, Rows = Paging.rows };
            return Ok(new { datalist, pages });
        }

        /// <summary>Paginated search: optional searchValue (BranchNameEN, BranchNameBN, Location), optional bankId.</summary>
        [HttpGet]
        public async Task<IActionResult> GetPaginatedOnSearch([FromQuery] string searchValue, [FromQuery] int? bankId, [FromQuery] Pagination pg)
        {
            var data = new GetPaginatedBankBranchOnSearch(searchValue, bankId, pg);
            var datalist = await mediator.Send(data);
            var pages = new Pages { TotalPages = Paging.pages, Rows = Paging.rows };
            return Ok(new { datalist, pages });
        }

        [HttpGet("{BankBranchId}")]
        public async Task<IQueryable<BankBranch>> GetFilteredByKeysAsyn(Int32 BankBranchId)
        {
            var data = new GetBankBranchOnKeys(BankBranchId);
            return await mediator.Send(data);
        }

        [HttpGet("{BankBranchId}")]
        public async Task<IQueryable<BankBranch>> GetOnConditionAsyn(Int32 BankBranchId)
        {
            var data = new GetBankBranchOnCondition(x => x.BankBranchId == BankBranchId);
            return await mediator.Send(data);
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] BankBranch model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new InsertBankBranch(model);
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
        public async Task<ResultViewModel> UpdateAsyn([FromBody] BankBranch model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new UpdateBankBranch(model);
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
        public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] BankBranch model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new SaveUpdateBankBranch(x => x.BankBranchId == model.BankBranchId, model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }

        [HttpDelete("{BankBranchId}")]
        public async Task<ResultViewModel> DeleteAsyn(Int32 BankBranchId)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new DeleteBankBranch(BankBranchId);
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
