using Commands.CommonCode;
using Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Queries.CommonCode;
using CommonCode = rab.Models.CommonCode;
using System;
using System.Buffers;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using ViewModels;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]

    public class CommonCodeController : ControllerBase
    {
        private IMediator mediator;
        private readonly TimeSpan DefaultCacheLifetime = TimeSpan.FromDays(1);
        private readonly ICommonCode ICode;
        public CommonCodeController(IMediator _mediator, ICommonCode _ICode)
        {
            mediator = _mediator;
            ICode = _ICode;
        }

        [HttpGet]
        public async Task<IQueryable<CommonCode>> GetAll()
        {
            var data = new GetAllCommonCode();
            return await mediator.Send(data);
        }
        [HttpPost]
        public async Task<IActionResult> GetAllPaginated(Pagination pagination)
        {
            var data = new GetAllPaginatedCommonCode(pagination);
            var datalist = await mediator.Send(data);
            Pages pages = new();
            pages.TotalPages = Paging.pages;
            pages.Rows = Paging.rows;
            return Ok(new { datalist, pages });
        }

        [HttpGet("{CodeId}")]
        public async Task<IQueryable<CommonCode>> GetFilteredByKeysAsyn(Int32 CodeId)
        {
            var data = new GetCommonCodeOnKeys(CodeId);
            return await mediator.Send(data);
        }
        [HttpGet("{CodeId}")]
        public async Task<IQueryable<CommonCode>> GetParentalInfoAsyn(Int32 CodeId)
        {
            var data = new GetCommonCodeParentalInfo(CodeId);
            return await mediator.Send(data);
        }
        [HttpGet("{CodeId}")]
        public async Task<IActionResult> GetOnConditionAsyn(Int32 CodeId)
        {
            var data = new GetCommonCodeOnCondition(x => x.CodeId == CodeId);
            var datalist =  await mediator.Send(data);
            return Ok(datalist);
        }

        [HttpGet("{CodeType}")]
        public async Task<IActionResult> GetActiveCommonCodeByTypeName(string CodeType)
        {
            var data = new GetCommonCodeOnCondition(x => x.CodeType == CodeType && x.Status == true);
            var datalist =  await mediator.Send(data);
            return Ok(datalist);
        }

        /// <summary>
        /// Returns active EmployeeType CommonCode rows filtered to the member types
        /// the current user has access to via IdentityUserMemberTypeAccess. Empty
        /// allowed-list returns an empty result (fail-closed).
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAccessibleMemberTypes()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(userId))
                return Ok(new System.Collections.Generic.List<CommonCode>());

            var data = await mediator.Send(new GetAccessibleMemberTypesForCurrentUser(userId));
            return Ok(data);
        }

        private string GetCurrentUserId()
        {
            return User?.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/userdata")?.Value
                ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User?.FindFirst("sub")?.Value
                ?? User?.FindFirst("Id")?.Value
                ?? "";
        }

        [HttpGet("{orgId}/{type}")]
        public async Task<IActionResult> GetActiveByOrgIdAndTypeAsyn(int orgId, string type)
        {
            var data = new GetCommonCodeOnCondition(x => x.OrgId == orgId && x.CodeType == type);
            var datalist =  await mediator.Send(data);
            return Ok(datalist);
        }

        [HttpGet("{parentId}")]
        public async Task<IActionResult> GetByParentIdAsyn(Int32 parentId)
        {
            var data = new GetCommonCodeOnCondition(x => x.ParentCodeId == parentId);
            var datalist =  await mediator.Send(data);
            return Ok(datalist);
        }

        [HttpGet("{parentId}")]
        public async Task<IActionResult> GetActiveCommonCodeByParentIdAsyn(Int32 parentId)
        {
            var data = new GetCommonCodeOnCondition(x => x.ParentCodeId == parentId && x.Status == true);
            var datalist =  await mediator.Send(data);
            return Ok(datalist);
        }

        [HttpGet("{codeType}")]
        public async Task<IActionResult> GetPaginatedOnConditionAsyn(string codeType, [FromQuery] Pagination pg)
        {
            var data = new GetPaginatedCommonCodeOnCondition(x => x.CodeType == codeType, pg);
            var datalist = await mediator.Send(data);
            Pages pages = new();
            pages.TotalPages = Paging.pages;
            pages.Rows = Paging.rows;
            return Ok(new { datalist, pages });
        }


        [HttpGet("{codeType}")]
        public async Task<IActionResult> GetPaginatedOnSearchAsyn(string codeType,[FromQuery] string searchValue, [FromQuery] Pagination pg)
        {
            var data = new GetPaginatedCommonCodeOnCondition(
                x => x.CodeType == codeType &&
                    (x.CodeValueBN.Contains(searchValue) ||
                     x.CodeValueEN.Contains(searchValue)),
                     pg);

            var datalist = await mediator.Send(data);
            Pages pages = new();
            pages.TotalPages = Paging.pages;
            pages.Rows = Paging.rows;
            return Ok(new { datalist, pages });
        }

        [HttpGet("{CodeType}")]
        public async Task<IQueryable<CommonCode>> GetByTypeAsyn(string CodeType)
        {
            var data = await ICode.GetCodesByTypesInRedis(CodeType, DefaultCacheLifetime);
            return data.AsQueryable();
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] CommonCode model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new InsertCommonCode(model);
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
        public async Task<ResultViewModel> UpdateAsyn([FromBody] CommonCode model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new UpdateCommonCode(model);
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
        public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] CommonCode model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new SaveUpdateCommonCode(x => x.CodeId == model.CodeId, model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }

        [HttpDelete("{CodeId}")]
        public async Task<ResultViewModel> DeleteAsyn(Int32 CodeId)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new DeleteCommonCode(CodeId);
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
