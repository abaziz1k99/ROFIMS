using System;
using rab.Models;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Commands.CourseInfo;
using Queries.CourseInfo;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
	[Authorize(AuthenticationSchemes = "Bearer")]
	[Route("rab/api/[controller]/[action]")]
	[ApiController]

    public class CourseInfoController : ControllerBase
            {
            private IMediator mediator;
            public CourseInfoController(IMediator _mediator)
            {
                mediator = _mediator;
            }
            
            [HttpGet]
            public async Task<IQueryable<CourseInfo>> GetAll()
            {
                var data = new GetAllCourseInfo();
                return await mediator.Send(data);
            }

            [HttpGet("{EmployeeId}")]
            public async Task<IQueryable<CourseInfo>> GetByEmployeeId(Int32 EmployeeId)
            {
                var data = new GetCourseInfoOnCondition(x => x.EmployeeId == EmployeeId);
                var result = await mediator.Send(data);
                // Oldest course first, so the rows read as a training history. Courses with
                // no start date sort last rather than leading (nullable ASC would put them
                // first); DateTo then CourseId break ties so the order is stable.
                return result
                    .OrderBy(x => x.DateFrom == null)
                    .ThenBy(x => x.DateFrom)
                    .ThenBy(x => x.DateTo)
                    .ThenBy(x => x.CourseId);
            }

            /// <summary>
            /// Server-side autocomplete for /emp-send-to-course's Select Employee RFTS picker.
            /// Returns up to <paramref name="take"/> (default 50, max 200) employees whose
            /// FullNameEN / ServiceId / RABID contains <paramref name="query"/>. Empty / whitespace
            /// query returns an empty list — the FE only fires once the user has typed at least
            /// one character (the underlying table has ~50k rows; an unfiltered fetch would
            /// crash the dropdown). Ex-members are always excluded; member-type access scope applies.
            /// </summary>
            [HttpGet("{courseNameId:int}")]
            public async Task<ActionResult<List<EmployeeSearchInfo>>> GetEmployeesNotCompletedByCourseName(
                int courseNameId,
                [FromQuery] string query = null,
                [FromQuery] int? take = null)
            {
                var filter = new EmployeeCourseFilterRequest
                {
                    Query = string.IsNullOrWhiteSpace(query) ? null : query.Trim(),
                    Take  = take
                };
                // CurrentUserId enables member-type access scoping in the handler.
                var req = new Queries.CourseInfo.GetEmployeesNotCompletedByCourseName(courseNameId, filter)
                    with { CurrentUserId = GetCurrentUserId() };
                var result = await mediator.Send(req);
                return Ok(result);
            }

            /// <summary>
            /// Table view for /emp-send-to-course: lists employees pending RFTS
            /// (EmployeeInfo.IsRFTSComplted NULL or false). Unlike the autocomplete
            /// endpoint, an empty query returns the full pending list. Optional filters:
            /// orgId, memberTypeId, rankId, tradeId, joiningDateFrom/To (yyyy-MM-dd),
            /// query (free-text Name/Service ID/RAB ID), take (hard cap). Ex-members are
            /// always excluded; member-type access scope applies.
            /// </summary>
            [HttpGet]
            public async Task<ActionResult<List<EmployeeSearchInfo>>> GetEmployeesPendingRfts(
                [FromQuery] string query = null,
                [FromQuery] int? orgId = null,
                [FromQuery] int? memberTypeId = null,
                [FromQuery] int? rankId = null,
                [FromQuery] int? tradeId = null,
                [FromQuery] string tradeIds = null,
                [FromQuery] DateOnly? joiningDateFrom = null,
                [FromQuery] DateOnly? joiningDateTo = null,
                [FromQuery] int? take = null,
                [FromQuery] bool onlyCourseRefMembers = false,
                [FromQuery] bool excludeCourseRefMembers = false,
                [FromQuery] int? currentCourseRefId = null)
            {
                // tradeIds: comma-separated trade code ids (the collapsed "N/A" option).
                var tradeIdList = (tradeIds ?? string.Empty)
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Select(s => int.TryParse(s, out var n) ? (int?)n : null)
                    .Where(n => n.HasValue)
                    .Select(n => n.Value)
                    .ToList();

                var filter = new EmployeeCourseFilterRequest
                {
                    Query = string.IsNullOrWhiteSpace(query) ? null : query.Trim(),
                    OrgId = orgId,
                    MemberTypeId = memberTypeId,
                    RankId = rankId,
                    TradeId = tradeId,
                    TradeIds = tradeIdList,
                    JoiningDateFrom = joiningDateFrom,
                    JoiningDateTo = joiningDateTo,
                    Take = take,
                    OnlyCourseRefMembers = onlyCourseRefMembers,
                    ExcludeCourseRefMembers = excludeCourseRefMembers,
                    CurrentCourseRefId = currentCourseRefId
                };
                var req = new Queries.CourseInfo.GetEmployeesPendingRfts(filter)
                    with { CurrentUserId = GetCurrentUserId() };
                var result = await mediator.Send(req);
                return Ok(result);
            }

            /// <summary>
            /// Marks a member exempt from RAB Orientation Training (RFTS): sets
            /// EmployeeInfo.IsRFTSComplted to NotApplicable and stores the reason in
            /// RftsRemark. The member then drops out of every pending-RFTS picker.
            /// Refused (409) when RFTS is already complete or the member is already
            /// selected onto a course.
            /// </summary>
            [HttpPost]
            public async Task<ResultViewModel> MarkRftsNotApplicable([FromBody] MarkRftsNotApplicableRequest request)
            {
                var req = (request ?? new MarkRftsNotApplicableRequest(0, null))
                    with { CurrentUserId = GetCurrentUserId() };
                var result = await mediator.Send(req);
                HttpContext.Response.StatusCode = result.StatusCode;
                return result;
            }

            private string? GetCurrentUserId()
            {
                return User?.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/userdata")?.Value
                    ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? User?.FindFirst("sub")?.Value
                    ?? User?.FindFirst("Id")?.Value;
            }

            /// <summary>Gets course list from vw_CourseInfoByEmployee by EmployeeId.</summary>
            [HttpGet("{employeeId}")]
            public async Task<ActionResult<List<CourseInfoByEmployeeView>>> GetViewByEmployeeId(int employeeId)
            {
                var result = await mediator.Send(new Queries.CourseInfo.GetCourseInfoByEmployeeView(employeeId));
                return Ok(result);
            }

            [HttpGet("{EmployeeId}/{CourseId}")]
            public async Task<IQueryable<CourseInfo>> GetFilteredByKeysAsyn(Int32 EmployeeId,Int32 CourseId)
            {
                var data = new GetCourseInfoOnKeys(EmployeeId,CourseId);
                return await mediator.Send(data);
            }

           [HttpGet("{EmployeeId}/{CourseId}")]
            public async Task<IQueryable<CourseInfo>> GetOnConditionAsyn(Int32 EmployeeId,Int32 CourseId)
            {
                var data = new GetCourseInfoOnCondition(x=> x.EmployeeId == EmployeeId && x.CourseId == CourseId);
                return await mediator.Send(data);
            }

            [HttpPost]
            public async Task<ResultViewModel> SaveAsyn([FromBody] CourseInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new InsertCourseInfo(model);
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
            public async Task<ResultViewModel> UpdateAsyn([FromBody] CourseInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new UpdateCourseInfo(model);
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
            public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] CourseInfo model)
            {
                ResultViewModel responses = new ResultViewModel();
                try
               {
                    var data = new SaveUpdateCourseInfo(x=>x.EmployeeId == model.EmployeeId && x.CourseId == model.CourseId,model);
                    responses = await mediator.Send(data);
                    HttpContext.Response.StatusCode = responses.StatusCode;
                }
                catch (Exception)
                {
                    throw;
                }
                return responses;
            }

            [HttpDelete("{EmployeeId}/{CourseId}")]
            public async Task<ResultViewModel> DeleteAsyn(Int32 EmployeeId,Int32 CourseId)
            {
                ResultViewModel responses = new ResultViewModel();
                try
                {
                    var data = new DeleteCourseInfo(EmployeeId,CourseId);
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
    
