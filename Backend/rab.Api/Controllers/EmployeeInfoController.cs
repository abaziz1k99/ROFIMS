using System;
using rab.Models;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Commands.EmployeeInfo;
using Interfaces;
using Queries.EmployeeInfo;
using Queries.IdentityUserMapping;
using Queries.PersonalInfo;
using ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using rab.Api.Services;
using System.Net;
using System.Net.Http;
using System.Threading;
namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]

    public class EmployeeInfoController : ControllerBase
    {
        private readonly Entity _db;
        private readonly EmployeeLookupScope _lookupScope;
        private IMediator mediator;
        private readonly IIdentityUserRabUnitAccessQuery _rabAccessQuery;
        private readonly IEmployeeServiceOverviewQuery _employeeOverviewQuery;
        private readonly IReportQuery reportQuery;
        private readonly IFaceRecognitionClient _faceClient;
        private readonly IConfiguration _config;
        private readonly IFaceSearchHistory _faceHistory;

        public EmployeeInfoController(
            IMediator _mediator,
            IIdentityUserRabUnitAccessQuery rabAccessQuery,
            IEmployeeServiceOverviewQuery employeeOverviewQuery,
            IReportQuery reportQuery,
            IFaceRecognitionClient faceClient,
            IConfiguration config,
            IFaceSearchHistory faceHistory,
            Entity db,
            EmployeeLookupScope lookupScope)
        {
            _db = db;
            _lookupScope = lookupScope;
            mediator = _mediator;
            _rabAccessQuery = rabAccessQuery;
            _employeeOverviewQuery = employeeOverviewQuery;
            this.reportQuery = reportQuery;
            _faceClient = faceClient;
            _config = config;
            _faceHistory = faceHistory;
        }

        [HttpGet]
        public async Task<IQueryable<EmployeeInfo>> GetAll()
        {
            return await _lookupScope.ApplyAsync(_db.EmployeeInfo.AsNoTracking(), GetCurrentUserId());
        }

        [HttpGet("{EmployeeID}")]
        public async Task<IQueryable<EmployeeInfo>> GetFilteredByKeysAsyn(Int32 EmployeeID)
        {
            return (await _lookupScope.ApplyAsync(_db.EmployeeInfo.AsNoTracking(), GetCurrentUserId())).Where(e => e.EmployeeID == EmployeeID);
        }

        [HttpGet("{EmployeeID}")]
        public async Task<IQueryable<EmployeeInfo>> GetOnConditionAsyn(Int32 EmployeeID)
        {
            return (await _lookupScope.ApplyAsync(_db.EmployeeInfo.AsNoTracking(), GetCurrentUserId())).Where(e => e.EmployeeID == EmployeeID);
        }

        [HttpGet]
        public async Task<ActionResult<List<EmployeeInfo>>> SearchByIdAsyn([FromQuery] string? rabId, [FromQuery] string? serviceId, [FromQuery] string? nid, [FromQuery] bool presentMemberOnly = false, [FromQuery] int? motherOrganization = null, [FromQuery] int? prefix = null, [FromQuery] int? excludeEmployeeId = null)
        {
            var allData = _db.EmployeeInfo.AsNoTracking();
            var result = allData.AsQueryable();

            if (!string.IsNullOrEmpty(rabId))
            {
                result = result.Where(x => x.RABID == rabId);
            }

            if (!string.IsNullOrEmpty(nid))
            {
                // Match against PersonalInfo.Nid (New NID) and PersonalInfo.NidOld (Old NID),
                // plus legacy EmployeeInfo.NID for any rows that still hold it directly.
                var personalInfoMatches = await mediator.Send(new GetPersonalInfoOnCondition(p => p.Nid == nid || p.NidOld == nid));
                var matchingEmployeeIds = personalInfoMatches.Select(p => p.EmployeeID).ToList();
                result = result.Where(x => x.NID == nid || matchingEmployeeIds.Contains(x.EmployeeID));
            }

            if (!string.IsNullOrEmpty(serviceId))
            {
                result = result.Where(x => x.ServiceId == serviceId);
            }

            if (presentMemberOnly)
            {
                result = result.Where(x => x.PostingStatus == PostingStatus.Servings);
            }

            if (motherOrganization.HasValue && motherOrganization.Value > 0)
            {
                result = result.Where(x => x.OrgId == motherOrganization.Value);
            }

            if (prefix.HasValue && prefix.Value > 0)
            {
                result = result.Where(x => x.Prefix == prefix.Value);
            }

            if (excludeEmployeeId.HasValue && excludeEmployeeId.Value > 0)
            {
                result = result.Where(x => x.EmployeeID != excludeEmployeeId.Value);
            }

            var accessible = await _lookupScope.ApplyAsync(result, GetCurrentUserId());
            if (await result.AnyAsync() && !await accessible.AnyAsync())
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "You do not have permission to view this employee." });
            result = accessible;

            return Ok(result.ToList());
        }

        /// <summary>
        /// Single-box personnel lookup: matches one term against ANY unique identifier —
        /// RAB ID, Service ID, Service ID Card No, NID / Old NID, Mobile, Office Mobile,
        /// Passport and Email. Returns every matching EmployeeInfo (Service ID can repeat
        /// across Mother Org / Prefix combinations, so the caller may get more than one).
        /// Applies the same org-scope gate as SearchByIdAsyn.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<EmployeeInfo>>> SearchByUniqueIdentifierAsyn([FromQuery] string? term, [FromQuery] bool presentMemberOnly = false)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return Ok(new List<EmployeeInfo>());
            }

            var needle = term.Trim();

            var allData = _db.EmployeeInfo.AsNoTracking();
            var result = allData.AsQueryable();

            // PersonalInfo holds Mobile / Office Mobile / Passport / Email / NID / Old NID.
            var personalMatches = await mediator.Send(new GetPersonalInfoOnCondition(p =>
                p.MobileNo == needle ||
                p.MobileNoOfficial == needle ||
                p.PassportNo == needle ||
                p.Nid == needle ||
                p.NidOld == needle ||
                p.Email == needle ||
                p.ServiceIdCardNo == needle));
            var personalEmployeeIds = personalMatches.Select(p => p.EmployeeID).ToList();

            // EmployeeInfo holds RAB ID / Service ID / legacy NID.
            result = result.Where(x =>
                x.RABID == needle ||
                x.ServiceId == needle ||
                x.NID == needle ||
                personalEmployeeIds.Contains(x.EmployeeID));

            if (presentMemberOnly)
            {
                result = result.Where(x => x.PostingStatus == PostingStatus.Servings);
            }

            var accessible = await _lookupScope.ApplyAsync(result, GetCurrentUserId());
            if (await result.AnyAsync() && !await accessible.AnyAsync())
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "You do not have permission to view this employee." });
            result = accessible;

            return Ok(result.ToList());
        }

        /// <summary>
        /// Gets employee search display info from vw_EmployeeSearchInfo (Rank, Corps, Trade, MotherOrganization, MemberType display names).
        /// Call after SearchByIdAsyn when employee is found; use EmployeeID to fetch this.
        /// </summary>
        [HttpGet("{EmployeeID}")]
        public async Task<ActionResult<EmployeeSearchInfo>> GetEmployeeSearchInfo(int EmployeeID)
        {
            if (!await _lookupScope.CanReadAsync(EmployeeID)) return NotFound();
            var result = await mediator.Send(new GetEmployeeSearchInfo(EmployeeID));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        /// <summary>
        /// Gets Supernumerary Employee Profile: core details (Service ID, RAB ID, Name, Rank, Corps, Trade, Mother Org, Last Unit, Location, Appointment, Date of Joining in RAB),
        /// four address blocks (Own Permanent, Own Present, Wife Permanent, Wife Present), and list of relievers (who are relieving this employee).
        /// </summary>
        [HttpGet("{EmployeeID}")]
        public async Task<ActionResult<SupernumeraryEmpProfile>> GetSupernumeraryEmpProfile(int EmployeeID)
        {
            // Member-type-only gate (no org-scope — supernumeraries aren't yet
            // placed on the org tree). Handler returns null both when the row
            // doesn't exist AND when the caller is out of scope — both surface
            // as 404 here to avoid leaking existence of out-of-scope ids.
            var result = await mediator.Send(new GetSupernumeraryEmpProfile(EmployeeID, GetCurrentUserId()));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        /// <summary>
        /// Gets employee profile (Basic Service + Other Personal Information) from vw_EmployeePersonalServiceOverview by EmployeeID.
        /// </summary>
        [HttpGet("{EmployeeID}")]
        public async Task<ActionResult<EmployeePersonalServiceOverview>> GetEmployeePersonalServiceOverview(int EmployeeID)
        {
            // CurrentUserId gates access: handler returns null both when the row
            // doesn't exist AND when the caller is out of scope — both surface
            // as 404 here to avoid leaking existence of out-of-scope ids.
            var result = await mediator.Send(new GetEmployeePersonalServiceOverview(EmployeeID, GetCurrentUserId()));
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpGet("{EmployeeID}")]
        public async Task<ActionResult<EmployeeBriefProfile>> GetEmployeeBriefProfile(int EmployeeID)
        {
            if (!await _lookupScope.CanReadAsync(EmployeeID)) return NotFound();
            var result = await mediator.Send(new GetEmployeeBriefProfile(EmployeeID));
            if (result == null) return NotFound();
            return Ok(result);
        }

        /// <summary>
        /// Checks whether the current user may view (and therefore add) the given employee,
        /// using the SAME two-axis access scope (member-type allowlist + org-tree closure)
        /// as the serving/ex-member lists. Returns { accessible, reason }.
        /// </summary>
        [HttpGet("{employeeId}")]
        public async Task<ActionResult<MemberAccessResultDto>> CheckMemberAccess(int employeeId)
        {
            var result = await mediator.Send(new CheckMemberAccess(employeeId) with { CurrentUserId = GetCurrentUserId() });
            return Ok(result);
        }

        /// <summary>
        /// Gets basic service information of serving members from vw_EmployeeServiceOverview.
        /// Conditions: PostingStatus = Servings, Status = true, RABID not null, DateOfCommission not null.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<EmployeeServiceOverview>>> GetBasicServiceInformationOfServingMember()
        {
            var result = await mediator.Send(new GetServingMembersBasicServiceInfo());
            return Ok(result);
        }

        /// <summary>
        /// Gets basic service information of serving members with server-side pagination.
        /// Conditions: PostingStatus = Servings, Status = true, RABID not null, DateOfCommission not null.
        /// Query: page_no (default 1), row_per_page (default 20).
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<object>> GetBasicServiceInformationOfServingMemberPaginated([FromQuery] Pagination pg)
        {
            var req = new GetServingMembersBasicServiceInfoPaginated(pg) with { CurrentUserId = GetCurrentUserId() };
            var (items, totalCount) = await mediator.Send(req);
            var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pg.row_per_page);
            return Ok(new { datalist = items, pages = new { Rows = totalCount, TotalPages = totalPages } });
        }

        /// <summary>
        /// Total count of presently-serving members (dashboard KPI):
        /// PostingStatus = Servings, scoped to the caller's member-type and org-tree access.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<object>> GetBasicServiceInformationOfServingMemberCount()
        {
            var count = await mediator.Send(new GetServingMembersBasicServiceInfoCount() { CurrentUserId = GetCurrentUserId() });
            return Ok(new { count });
        }

        /// <summary>
        /// Gets filter dropdown options for presently serving members (RAB units, ranks, corps, trades, districts, appointments).
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ServingMemberFilterOptions>> GetServingMemberFilterOptions()
        {
            var result = await mediator.Send(new GetServingMemberFilterOptions());
            return Ok(result);
        }

        /// <summary>
        /// Gets serving member counts per org tree CommonCode node (rollup from placement up to root). Aligns with /basic-setup/org-tree hierarchy.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<OrganogramCountItem>>> GetServingOrganogramCounts()
        {
            var result = await mediator.Send(new GetServingOrganogramCounts());
            return Ok(result);
        }

        /// <summary>
        /// Gets basic service information of serving members with filter and server-side pagination.
        /// Filter: RAB ID, Service ID, NID, Name (Bangla/English), Present RAB Unit, Rank, Corps, Trade, RAB duration (From/To),
        /// Permanent Address District (Won Home District), Wife Permanent Address District (Wife Home District), Appointment.
        /// Body: { "pagination": { "page_no", "row_per_page" }, "filter": { ... } }.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<object>> GetBasicServiceInformationOfServingMemberPaginatedFiltered([FromBody] ServingMemberPaginatedFilterRequest request)
        {
            if (request?.Pagination == null)
                return BadRequest("Pagination is required.");
            var mediatorReq = new GetServingMembersBasicServiceInfoPaginatedFiltered(request.Pagination, request.Filter ?? new ServingMemberFilterRequest()) with { CurrentUserId = GetCurrentUserId() };
            var (items, totalCount) = await mediator.Send(mediatorReq);
            var pg = request.Pagination;
            var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pg.row_per_page);
            return Ok(new { datalist = items, pages = new { Rows = totalCount, TotalPages = totalPages } });
        }

        /// <summary>
        /// Gets basic service information of ex-members (PostingStatus = ExMember). RAB Unit from Top 1 PreviousRABServiceInfo ORDER BY ServiceFrom DESC.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<EmployeeServiceOverview>>> GetBasicServiceInformationOfExMember()
        {
            var result = await mediator.Send(new GetExMembersBasicServiceInfo());
            return Ok(result);
        }

        /// <summary>
        /// Gets basic service information of ex-members with server-side pagination.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<object>> GetBasicServiceInformationOfExMemberPaginated([FromQuery] Pagination pg)
        {
            var req = new GetExMembersBasicServiceInfoPaginated(pg) with { CurrentUserId = GetCurrentUserId() };
            var (items, totalCount) = await mediator.Send(req);
            var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pg.row_per_page);
            return Ok(new { datalist = items, pages = new { Rows = totalCount, TotalPages = totalPages } });
        }

        /// <summary>
        /// Gets basic service information of ex-members with filter and server-side pagination.
        /// Body: { "pagination": { "page_no", "row_per_page" }, "filter": { ... } }.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<object>> GetBasicServiceInformationOfExMemberPaginatedFiltered([FromBody] ServingMemberPaginatedFilterRequest request)
        {
            if (request?.Pagination == null)
                return BadRequest("Pagination is required.");
            var mediatorReq = new GetExMembersBasicServiceInfoPaginatedFiltered(request.Pagination, request.Filter ?? new ServingMemberFilterRequest()) with { CurrentUserId = GetCurrentUserId() };
            var (items, totalCount) = await mediator.Send(mediatorReq);
            var pg = request.Pagination;
            var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pg.row_per_page);
            return Ok(new { datalist = items, pages = new { Rows = totalCount, TotalPages = totalPages } });
        }

        /// <summary>
        /// Gets employee list (vw_EmployeeList) filtered by org IDs and member type ID.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<List<EmployeeList>>> GetEmployeeList(
            [FromBody] GetEmployeeListRequest request)
        {
            if (request?.OrgIds == null)
                return BadRequest("OrgIds is required.");
            var result = await mediator.Send(request);
            return Ok(result);
        }

        /// <summary>
        /// Gets supernumerary list (PostingStatus = Supernumerary). All filters optional (OrgIds, MemberTypeId, RankId, TradeId, date ranges).
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<List<EmployeeList>>> GetSupernumeraryList(
            [FromBody] GetSupernumeraryListRequest? request)
        {
            // Always source the user id from the JWT; never trust what the client sends.
            var scoped = (request ?? new GetSupernumeraryListRequest(null, null, null, null, null, null, null, null, null, null))
                with { CurrentUserId = GetCurrentUserId() };
            var result = await mediator.Send(scoped);
            return Ok(result);
        }

        /// <summary>
        /// Rows for the "নতুন আগত সদস্যদের র‍্যাব আইডি বরাদ্দকরণ" export. The caller
        /// posts the employee ids it already has on screen, so the printed roll
        /// matches the filtered list exactly.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetSupernumeraryNominalRoll(
            [FromBody] Queries.EmployeeInfo.GetSupernumeraryNominalRollRequest request)
        {
            var result = await mediator.Send(
                request ?? new Queries.EmployeeInfo.GetSupernumeraryNominalRollRequest(new List<int>()));
            return Ok(result);
        }

        private string? GetCurrentUserId()
        {
            return User?.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/userdata")?.Value
                ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User?.FindFirst("sub")?.Value
                ?? User?.FindFirst("Id")?.Value;
        }

        /// <summary>
        /// Flattens a <see cref="ReportAccessibleScope"/> into the JSON shape the
        /// FE expects on the report response wrappers. Centralised so every
        /// /employee-reports endpoint emits the same shape.
        /// </summary>
        private static object BuildScopeWrapper(ReportAccessibleScope scope) => new
        {
            rabUnitNames        = scope.RabUnitNames,
            rabUnitNamesBN      = scope.RabUnitNamesBN,
            memberTypeNames     = scope.MemberTypeNames,
            memberTypeNamesBN   = scope.MemberTypeNamesBN,
            orgScopeRestricted  = scope.OrgScopeRestricted
        };

        /// <summary>
        /// Gets employees where IsSendingNotesheetStatus equals the given status (e.g. draft). Used by Add Draft New Posting.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<EmployeeList>>> GetEmployeesByIsSendingNotesheetStatus([FromQuery] string status = "draft")
        {
            var result = await mediator.Send(new GetEmployeesByIsSendingNotesheetStatusRequest(status));
            return Ok(result);
        }

        /// <summary>
        /// Gets serving employees (PostingStatus=Servings) not in any posting process (IsSendingNotesheetStatus is null).
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<EmployeeList>>> GetServingEmployeesAvailableForPosting()
        {
            var result = await mediator.Send(new GetServingEmployeesAvailableForPostingRequest());
            return Ok(result);
        }

        /// <summary>
        /// Gets supernumerary list with server-side pagination. Body: OrgIds (optional), MemberTypeId (optional), RankId (optional), pagination: { page_no, row_per_page }.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<object>> GetSupernumeraryListPaginated(
            [FromBody] GetSupernumeraryListPaginatedRequest request)
        {
            if (request?.Pagination == null)
                return BadRequest("Pagination is required.");
            // Always source the user id from the JWT; never trust what the client sends.
            var scoped = request with { CurrentUserId = GetCurrentUserId() };
            var (items, totalCount) = await mediator.Send(scoped);
            var pg = scoped.Pagination;
            var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pg.row_per_page);
            return Ok(new { datalist = items, pages = new { Rows = totalCount, TotalPages = totalPages } });
        }

        /// <summary>
        /// Gets employees by PostingStatus (e.g. PendingForJoining). All filters optional.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<List<EmployeeList>>> GetEmployeesByPostingStatus(
            [FromBody] GetEmployeesByPostingStatusRequest request)
        {
            var result = await mediator.Send(request);
            return Ok(result);
        }

        /// <summary>
        /// Gets employees by PostingStatus with server-side pagination and text filters.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<object>> GetEmployeesByPostingStatusPaginated(
            [FromBody] GetEmployeesByPostingStatusPaginatedRequest request)
        {
            if (request?.Pagination == null)
                return BadRequest("Pagination is required.");
            if (string.IsNullOrWhiteSpace(request.PostingStatus))
                return BadRequest("PostingStatus is required.");
            var (items, totalCount) = await mediator.Send(request);
            var pg = request.Pagination;
            var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pg.row_per_page);
            return Ok(new { datalist = items, pages = new { Rows = totalCount, TotalPages = totalPages } });
        }

        /// <summary>
        /// Lightweight: returns ONLY the caller's report access-scope snapshot
        /// (RAB unit names, member-type names, orgScopeRestricted flag). The
        /// /employee-reports parent UI calls this on init so it can lock its
        /// shared PostingStatus dropdown before any child report has fired.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<object>> GetMyReportAccessScope()
        {
            var scope = await reportQuery.GetMyReportAccessScopeAsync(GetCurrentUserId());
            return Ok(new
            {
                rabUnitNames        = scope.RabUnitNames,
                rabUnitNamesBN      = scope.RabUnitNamesBN,
                memberTypeNames     = scope.MemberTypeNames,
                memberTypeNamesBN   = scope.MemberTypeNamesBN,
                orgScopeRestricted  = scope.OrgScopeRestricted
            });
        }

        /// <summary>
        /// Report A: Member/Appointment. Body: OrgId, RankId, TradeId, JoiningDateFrom, JoiningDateTo (optional), Pagination (required).
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<object>> GetMemberAppointmentReport([FromBody] MemberAppointmentReportRequest request)
        {
            if (request?.Pagination == null)
                return BadRequest("Pagination is required.");
            var mediatorReq = new GetMemberAppointmentReportRequest(request) with { CurrentUserId = GetCurrentUserId() };
            var result = await mediator.Send(mediatorReq);
            var pg = request.Pagination;
            var totalPages = result.TotalCount == 0 ? 0 : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);
            return Ok(new
            {
                datalist = result.Items,
                pages = new { Rows = result.TotalCount, TotalPages = totalPages },
                accessibleScope = new
                {
                    rabUnitNames        = result.Scope.RabUnitNames,
                    rabUnitNamesBN      = result.Scope.RabUnitNamesBN,
                    memberTypeNames     = result.Scope.MemberTypeNames,
                    memberTypeNamesBN   = result.Scope.MemberTypeNamesBN,
                    orgScopeRestricted  = result.Scope.OrgScopeRestricted
                }
            });
        }

        /// <summary>
        /// Report B: Batch/Course. Body: OrgId, RankId, TradeId, CourseBatchId (optional), Pagination (required).
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<object>> GetBatchCourseReport([FromBody] BatchCourseReportRequest request)
        {
            if (request?.Pagination == null) return BadRequest("Pagination is required.");
            var mReq = new GetBatchCourseReportRequest(request) with { CurrentUserId = GetCurrentUserId() };
            var result = await mediator.Send(mReq);
            var pg = request.Pagination;
            var totalPages = result.TotalCount == 0 ? 0 : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);
            return Ok(new { datalist = result.Items, pages = new { Rows = result.TotalCount, TotalPages = totalPages }, accessibleScope = BuildScopeWrapper(result.Scope) });
        }

        /// <summary>
        /// Report C: Education. Body: OrgId, RankId, TradeId, QualificationId, SubjectId (optional), Pagination (required).
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<object>> GetEducationReport([FromBody] EducationReportRequest request)
        {
            if (request?.Pagination == null) return BadRequest("Pagination is required.");
            var mReq = new GetEducationReportRequest(request) with { CurrentUserId = GetCurrentUserId() };
            var result = await mediator.Send(mReq);
            var pg = request.Pagination;
            var totalPages = result.TotalCount == 0 ? 0 : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);
            return Ok(new { datalist = result.Items, pages = new { Rows = result.TotalCount, TotalPages = totalPages }, accessibleScope = BuildScopeWrapper(result.Scope) });
        }

        /// <summary>
        /// Report: Mother Org. Body: OrgId, RankId, TradeId, CommonCodeId (optional), Pagination (required).
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<object>> GetMotherOrgReport([FromBody] GenericReportRequest request)
        {
            if (request?.Pagination == null) return BadRequest("Pagination is required.");
            var mReq = new GetMotherOrgReportRequest(request) with { CurrentUserId = GetCurrentUserId() };
            var result = await mediator.Send(mReq);
            var pg = request.Pagination;
            var totalPages = result.TotalCount == 0 ? 0 : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);
            return Ok(new { datalist = result.Items, pages = new { Rows = result.TotalCount, TotalPages = totalPages }, accessibleScope = BuildScopeWrapper(result.Scope) });
        }

        /// <summary>
        /// Report: Officer Type. Body: OrgId, RankId, TradeId, CommonCodeId (optional), Pagination (required).
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<object>> GetOfficerTypeReport([FromBody] GenericReportRequest request)
        {
            if (request?.Pagination == null) return BadRequest("Pagination is required.");
            var mReq = new GetOfficerTypeReportRequest(request) with { CurrentUserId = GetCurrentUserId() };
            var result = await mediator.Send(mReq);
            var pg = request.Pagination;
            var totalPages = result.TotalCount == 0 ? 0 : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);
            return Ok(new { datalist = result.Items, pages = new { Rows = result.TotalCount, TotalPages = totalPages }, accessibleScope = BuildScopeWrapper(result.Scope) });
        }

        /// <summary>
        /// Report: Corps. Body: OrgId, RankId, TradeId, CommonCodeId or CommonCodeIds (the latter
        /// collapses the multiple "N/A" rows into a single dropdown option), Pagination (required).
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<object>> GetCorpsReport([FromBody] GenericReportRequest request)
        {
            if (request?.Pagination == null) return BadRequest("Pagination is required.");
            var mReq = new GetCorpsReportRequest(request) with { CurrentUserId = GetCurrentUserId() };
            var result = await mediator.Send(mReq);
            var pg = request.Pagination;
            var totalPages = result.TotalCount == 0 ? 0 : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);
            return Ok(new { datalist = result.Items, pages = new { Rows = result.TotalCount, TotalPages = totalPages }, accessibleScope = BuildScopeWrapper(result.Scope) });
        }

        /// <summary>
        /// Report: Trade. Body: OrgId, RankId, CommonCodeId or CommonCodeIds (the latter
        /// collapses the multiple "N/A" rows into a single dropdown option), Pagination (required).
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<object>> GetTradeReport([FromBody] GenericReportRequest request)
        {
            if (request?.Pagination == null) return BadRequest("Pagination is required.");
            var mReq = new GetTradeReportRequest(request) with { CurrentUserId = GetCurrentUserId() };
            var result = await mediator.Send(mReq);
            var pg = request.Pagination;
            var totalPages = result.TotalCount == 0 ? 0 : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);
            return Ok(new { datalist = result.Items, pages = new { Rows = result.TotalCount, TotalPages = totalPages }, accessibleScope = BuildScopeWrapper(result.Scope) });
        }

        /// <summary>
        /// Report: RAB Unit. Body: OrgId, RankId, TradeId, CommonCodeId (optional), Pagination (required).
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<object>> GetRabUnitReport([FromBody] GenericReportRequest request)
        {
            if (request?.Pagination == null) return BadRequest("Pagination is required.");
            var mReq = new GetRabUnitReportRequest(request) with { CurrentUserId = GetCurrentUserId() };
            var result = await mediator.Send(mReq);
            var pg = request.Pagination;
            var totalPages = result.TotalCount == 0 ? 0 : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);
            return Ok(new { datalist = result.Items, pages = new { Rows = result.TotalCount, TotalPages = totalPages }, accessibleScope = BuildScopeWrapper(result.Scope) });
        }

        /// <summary>
        /// Report: Wings. Body: OrgId, RankId, TradeId, CommonCodeId (optional), Pagination (required).
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<object>> GetWingsReport([FromBody] GenericReportRequest request)
        {
            if (request?.Pagination == null) return BadRequest("Pagination is required.");
            var mReq = new GetWingsReportRequest(request) with { CurrentUserId = GetCurrentUserId() };
            var result = await mediator.Send(mReq);
            var pg = request.Pagination;
            var totalPages = result.TotalCount == 0 ? 0 : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);
            return Ok(new { datalist = result.Items, pages = new { Rows = result.TotalCount, TotalPages = totalPages }, accessibleScope = BuildScopeWrapper(result.Scope) });
        }

        /// <summary>
        /// Report: Blood Group. Body: OrgId, RankId, TradeId, BloodGroup (string, optional),
        /// PostingStatus (optional), Pagination (required). Joins
        /// vw_EmployeePersonalServiceOverview which already exposes BloodGroup from PersonalInfo.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<object>> GetBloodGroupReport([FromBody] BloodGroupReportRequest request)
        {
            if (request?.Pagination == null) return BadRequest("Pagination is required.");
            var mReq = new GetBloodGroupReportRequest(request) with { CurrentUserId = GetCurrentUserId() };
            var result = await mediator.Send(mReq);
            var pg = request.Pagination;
            var totalPages = result.TotalCount == 0 ? 0 : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);
            return Ok(new { datalist = result.Items, pages = new { Rows = result.TotalCount, TotalPages = totalPages }, accessibleScope = BuildScopeWrapper(result.Scope) });
        }

        /// <summary>
        /// Report: Confidential Remarks. Only members with at least one confidential
        /// remark are returned. Optional RemarksSearchText applies Contains on remark text.
        /// Supports multi-select Org/MemberType/Rank/Corps/Trade/RabOrgNode filters.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<object>> GetConfidentialRemarksReport([FromBody] ConfidentialRemarksReportRequest request)
        {
            if (request?.Pagination == null) return BadRequest("Pagination is required.");
            var mReq = new GetConfidentialRemarksReportRequest(request) with { CurrentUserId = GetCurrentUserId() };
            var result = await mediator.Send(mReq);
            var pg = request.Pagination;
            var totalPages = result.TotalCount == 0 ? 0 : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);
            return Ok(new { datalist = result.Items, pages = new { Rows = result.TotalCount, TotalPages = totalPages }, accessibleScope = BuildScopeWrapper(result.Scope) });
        }

        /// <summary>
        /// Report: Personal Qualification. Body: OrgId, RankId, TradeId, CommonCodeId
        /// (PersonalQualification CodeId, optional), PostingStatus (optional), Pagination
        /// (required). Filters vw_EmployeePersonalServiceOverview.PersonalQualificationId.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<object>> GetPersonalQualificationReport([FromBody] GenericReportRequest request)
        {
            if (request?.Pagination == null) return BadRequest("Pagination is required.");
            var mReq = new GetPersonalQualificationReportRequest(request) with { CurrentUserId = GetCurrentUserId() };
            var result = await mediator.Send(mReq);
            var pg = request.Pagination;
            var totalPages = result.TotalCount == 0 ? 0 : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);
            return Ok(new { datalist = result.Items, pages = new { Rows = result.TotalCount, TotalPages = totalPages }, accessibleScope = BuildScopeWrapper(result.Scope) });
        }

        /// <summary>
        /// Report: Professional Qualification. Body: OrgId, RankId, TradeId, CommonCodeId
        /// (ProfessionalQualification CodeId, optional), PostingStatus (optional), Pagination
        /// (required). Filters vw_EmployeePersonalServiceOverview.ProfessionalQualificationId.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<object>> GetProfessionalQualificationReport([FromBody] GenericReportRequest request)
        {
            if (request?.Pagination == null) return BadRequest("Pagination is required.");
            var mReq = new GetProfessionalQualificationReportRequest(request) with { CurrentUserId = GetCurrentUserId() };
            var result = await mediator.Send(mReq);
            var pg = request.Pagination;
            var totalPages = result.TotalCount == 0 ? 0 : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);
            return Ok(new { datalist = result.Items, pages = new { Rows = result.TotalCount, TotalPages = totalPages }, accessibleScope = BuildScopeWrapper(result.Scope) });
        }

        /// <summary>
        /// Report: Address Location (Division/District/Upazila/Post Office).
        /// Filters employees by permanent address location and PostingStatus.
        /// "Supernumerary" status includes Pending and PendingForJoining.
        /// Body: DivisionId, DistrictId, UpazilaId, PostOfficeId, PostingStatus (optional), Pagination (required).
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<object>> GetAddressLocationReport([FromBody] AddressLocationReportRequest request)
        {
            if (request?.Pagination == null)
                return BadRequest("Pagination is required.");
            var mediatorReq = new Queries.EmployeeInfo.GetAddressLocationReportRequest(request)
                with { CurrentUserId = GetCurrentUserId() };
            var result = await mediator.Send(mediatorReq);
            var pg = request.Pagination;
            var totalPages = result.TotalCount == 0 ? 0 : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);
            return Ok(new
            {
                datalist = result.Items,
                pages = new { Rows = result.TotalCount, TotalPages = totalPages },
                accessibleScope = new
                {
                    rabUnitNames        = result.AccessibleRabUnitNames,
                    rabUnitNamesBN      = result.AccessibleRabUnitNamesBN,
                    memberTypeNames     = result.AccessibleMemberTypeNames,
                    memberTypeNamesBN   = result.AccessibleMemberTypeNamesBN,
                    orgScopeRestricted  = result.OrgScopeRestricted
                }
            });
        }

        /// <summary>
        /// Report: RAB Rank. Body: OrgId, TradeId, CommonCodeId (EquivalentName CodeId, optional),
        /// PostingStatus (optional), Pagination (required). Returns employees whose MotherOrgRank
        /// maps to the selected EquivalentName via the RankEquivalent table.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<object>> GetRabRankReport([FromBody] GenericReportRequest request)
        {
            if (request?.Pagination == null) return BadRequest("Pagination is required.");
            var mReq = new GetRabRankReportRequest(request) with { CurrentUserId = GetCurrentUserId() };
            var result = await mediator.Send(mReq);
            var pg = request.Pagination;
            var totalPages = result.TotalCount == 0 ? 0 : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);
            return Ok(new { datalist = result.Items, pages = new { Rows = result.TotalCount, TotalPages = totalPages }, accessibleScope = BuildScopeWrapper(result.Scope) });
        }

        /// <summary>
        /// Report: Special Qualification. Body: OrgId, RankId, TradeId, CommonCodeId
        /// (SpecialQualification CodeId, optional), PostingStatus (optional), Pagination (required).
        /// Matches employees whose EmployeeInfo.SpecialQualifications CSV contains the selected id.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<object>> GetSpecialQualificationReport([FromBody] GenericReportRequest request)
        {
            if (request?.Pagination == null) return BadRequest("Pagination is required.");
            var mReq = new GetSpecialQualificationReportRequest(request) with { CurrentUserId = GetCurrentUserId() };
            var result = await mediator.Send(mReq);
            var pg = request.Pagination;
            var totalPages = result.TotalCount == 0 ? 0 : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);
            return Ok(new { datalist = result.Items, pages = new { Rows = result.TotalCount, TotalPages = totalPages }, accessibleScope = BuildScopeWrapper(result.Scope) });
        }

        /// <summary>
        /// Report: Combined Member Type Serving. Cascaded filters MemberTypeId -> RabUnitId -> RabWingId,
        /// plus OrgId, RankId, JoiningInRab range, ServiceHistory range. Defaults to currently-serving members
        /// when PostingStatus is null/empty. Body fields all optional except Pagination.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<object>> GetMemberTypeServingReport([FromBody] MemberTypeServingReportRequest request)
        {
            if (request?.Pagination == null) return BadRequest("Pagination is required.");
            var mReq = new GetMemberTypeServingReportRequest(request) with { CurrentUserId = GetCurrentUserId() };
            var result = await mediator.Send(mReq);
            var pg = request.Pagination;
            var totalPages = result.TotalCount == 0 ? 0 : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);
            return Ok(new { datalist = result.Items, pages = new { Rows = result.TotalCount, TotalPages = totalPages }, accessibleScope = BuildScopeWrapper(result.Scope) });
        }

        /// <summary>
        /// Report: Family Member Occupation. Body: RelationId, OccupationId, PostingStatus (optional), Pagination (required).
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<object>> GetFamilyOccupationReport([FromBody] FamilyOccupationReportRequest request)
        {
            if (request?.Pagination == null)
                return BadRequest("Pagination is required.");
            var result = await mediator.Send(new GetFamilyOccupationReportRequest(request, GetCurrentUserId()));
            var pg = request.Pagination;
            var totalPages = result.TotalCount == 0 ? 0 : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);
            return Ok(new
            {
                datalist = result.Items,
                pages = new { Rows = result.TotalCount, TotalPages = totalPages },
                accessibleScope = BuildScopeWrapper(result.Scope)
            });
        }


        /// <summary>
        /// Report: Present Status by Mother Organization (pivot/cross-tab).
        /// Returns dynamic columns (mother orgs) and rows (status types) with employee counts.
        /// Body: PostingStatus (optional).
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<PresentStatusByMotherOrgReportResponse>> GetPresentStatusByMotherOrgReport(
            [FromBody] PresentStatusByMotherOrgReportRequest request)
        {
            var result = await mediator.Send(
                new Queries.EmployeeInfo.GetPresentStatusByMotherOrgReportRequest(request ?? new()));
            return Ok(result);
        }

        /// <summary>
        /// Report: Present Status Unit Wise (pivot/cross-tab).
        /// Returns rows (wings/battalions) and dynamic month columns with employee counts.
        /// RTU filter is fixed (PresentStatusType = RTUOnDisciplineIssue).
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<PresentStatusUnitWiseReportResponse>> GetPresentStatusUnitWiseReport(
            [FromBody] PresentStatusUnitWiseReportRequest request)
        {
            var result = await mediator.Send(
                new Queries.EmployeeInfo.GetPresentStatusUnitWiseReportRequest(request ?? new()));
            return Ok(result);
        }


        /// <summary>
        /// Allocates RAB ID for employees by EmployeeID (primary key). Uses RabIdSerial table per EmployeeType (CurrentId).
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<List<AllocateRabIdResultItem>>> AllocateRabId(
            [FromBody] AllocateRabIdRequest request)
        {
            if (request?.EmployeeIds == null || request.EmployeeIds.Count == 0)
                return BadRequest("EmployeeIds is required and must not be empty.");
            var result = await mediator.Send(new AllocateRabIdCommand(request.EmployeeIds));
            return Ok(result);
        }

        [HttpPost]
        public async Task<ResultViewModel> SaveAsyn([FromBody] EmployeeInfo model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new InsertEmployeeInfo(model);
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
        public async Task<ResultViewModel> UpdateAsyn([FromBody] EmployeeInfo model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new UpdateEmployeeInfo(model);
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
        public async Task<ResultViewModel> SaveUpdateAsyn([FromBody] EmployeeInfo model)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new SaveUpdateEmployeeInfo(x => x.EmployeeID == model.EmployeeID, model);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }

        [HttpDelete("{EmployeeID}")]
        public async Task<ResultViewModel> DeleteAsyn(Int32 EmployeeID)
        {
            ResultViewModel responses = new ResultViewModel();
            try
            {
                var data = new DeleteEmployeeInfo(EmployeeID);
                responses = await mediator.Send(data);
                HttpContext.Response.StatusCode = responses.StatusCode;
            }
            catch (Exception)
            {
                throw;
            }
            return responses;
        }

        /// <summary>
        /// Sets IsSendingNotesheetStatus for multiple employees in bulk (e.g. draftInterPosting).
        /// Used when sending from Presently Serving Members to inter posting process.
        /// Each item may include an optional InterPostingRemark.
        /// </summary>
        [HttpPost]
        public async Task<ResultViewModel> SetBulkIsSendingNotesheetStatus([FromBody] SetBulkIsSendingNotesheetStatusRequest request)
        {
            if (request?.Employees == null || request.Employees.Count == 0 || request.Employees.Any(e => e == null))
                return new ResultViewModel { StatusCode = 400, Description = "Employees is required." };
            var cmd = new SetBulkIsSendingNotesheetStatus(
                request.Employees.Select(e => new Commands.EmployeeInfo.EmployeeSendingItem(e.EmployeeId, e.InterPostingRemark, e.InterPostingRemarkType)).ToList(),
                request.IsSendingNotesheetStatus ?? string.Empty
            );
            var result = await mediator.Send(cmd);
            HttpContext.Response.StatusCode = result.StatusCode;
            return result;
        }

        /// <summary>
        /// Gets employees marked for inter posting (IsSendingNotesheetStatus = draftInterPosting)
        /// that are NOT yet in DraftInterPostingDetail.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<EmployeeList>>> GetEmployeesMarkedForInterPosting()
        {
            var result = await mediator.Send(new GetEmployeesMarkedForInterPostingRequest());
            return Ok(result);
        }

        /// <summary>
        /// Sets IsSendingNotesheetStatus for an employee (e.g. draft, draftPosting, draftNotesheet).
        /// Used when sending from Supernumerary List to new posting list.
        /// </summary>
        [HttpPost]
        public async Task<ResultViewModel> SetIsSendingNotesheetStatus([FromBody] SetIsSendingNotesheetStatusRequest request)
        {
            if (request == null || request.EmployeeId <= 0)
                return new ResultViewModel { StatusCode = 400, Description = "Invalid request" };
            var cmd = new SetIsSendingNotesheetStatus(request.EmployeeId, request.IsSendingNotesheetStatus ?? string.Empty, request.SendingRemark, request.SendingRemarkType);
            var result = await mediator.Send(cmd);
            HttpContext.Response.StatusCode = result.StatusCode;
            return result;
        }

        /// <summary>
        /// Uploads a signature image for an employee. Accepts multipart/form-data with EmployeeId and file.
        /// Max file size: 1 MB. Signature is stored as byte array in EmployeeInfo.Signature.
        /// </summary>
        [HttpPost]
        public async Task<ResultViewModel> UploadSignature([FromForm] int employeeId, [FromForm] IFormFile file)
        {
            if (employeeId <= 0 || file == null || file.Length == 0)
                return new ResultViewModel { StatusCode = 400, Description = "EmployeeId and file are required." };

            if (file.Length > 1 * 1024 * 1024)
                return new ResultViewModel { StatusCode = 400, Description = "File size must be less than 1 MB." };

            using var ms = new System.IO.MemoryStream();
            await file.CopyToAsync(ms);
            var bytes = ms.ToArray();

            var cmd = new Commands.EmployeeInfo.UploadSignature(employeeId, bytes);
            var result = await mediator.Send(cmd);
            HttpContext.Response.StatusCode = result.StatusCode;
            return result;
        }

        /// <summary>
        /// Updates PostingStatus for multiple employees (e.g. after final approval of a posting notesheet).
        /// </summary>
        [HttpPost]
        public async Task<ResultViewModel> UpdatePostingStatus([FromBody] UpdatePostingStatusRequest request)
        {
            if (request?.EmployeeIds == null || request.EmployeeIds.Count == 0)
                return new ResultViewModel { StatusCode = 400, Description = "EmployeeIds is required." };
            var cmd = new Commands.EmployeeInfo.UpdatePostingStatus(request.EmployeeIds, request.PostingStatus ?? string.Empty);
            var result = await mediator.Send(cmd);
            HttpContext.Response.StatusCode = result.StatusCode;
            return result;
        }

        /// <summary>
        /// Gets the signature image for an employee by EmployeeID. Returns the image file or 404.
        /// </summary>
        [HttpGet("{EmployeeID}")]
        public async Task<IActionResult> GetSignature(int EmployeeID)
        {
            var bytes = await mediator.Send(new Queries.EmployeeInfo.GetSignature(EmployeeID));
            if (bytes == null || bytes.Length == 0)
                return NotFound();

            return File(bytes, "image/png", "signature.png");
        }

        // ===================== Face Recognition (proxy to Python API) =====================

        /// <summary>
        /// Maps a Face-API failure to a client response. Upstream auth failures
        /// (401/403 between ROFIMS and the Python service) are deliberately NOT
        /// surfaced as 401/403 to the browser — that would trip the frontend's
        /// "session expired → logout" interceptor. They become 502 Bad Gateway.
        /// </summary>
        private IActionResult FaceError(FaceApiException ex)
        {
            if (ex.StatusCode == HttpStatusCode.Unauthorized || ex.StatusCode == HttpStatusCode.Forbidden)
                return StatusCode((int)HttpStatusCode.BadGateway,
                    new { message = "Face recognition service authentication failed. Check FaceApi credentials.", detail = ex.Message });
            return StatusCode((int)ex.StatusCode, new { message = ex.Message });
        }

        /// <summary>
        /// Enrolls one or more face images for an employee into the separate Face
        /// Recognition service (FaceDB). Accepts multipart/form-data with EmployeeId,
        /// one or more files, and an optional source (enrollment | id_card | manual).
        /// The images are stored in FaceDB and indexed for later recognition.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> EnrollFaces(
            [FromForm] int employeeId,
            [FromForm] List<IFormFile> files,
            [FromForm] string source = "enrollment",
            CancellationToken ct = default)
        {
            if (employeeId <= 0)
                return BadRequest(new { message = "EmployeeId is required." });
            if (_db.OrganizationScopeRestricted && !await _db.EmployeeInfo.AnyAsync(e => e.EmployeeID == employeeId, ct))
                return NotFound();
            if (files == null || files.Count == 0)
                return BadRequest(new { message = "At least one image file is required." });

            var maxFiles = _config.GetValue("FaceApi:MaxFilesPerRequest", 10);
            if (files.Count > maxFiles)
                return BadRequest(new { message = $"You can upload at most {maxFiles} images per request." });

            var maxBytes = _config.GetValue("FaceApi:MaxImageSizeMB", 10) * 1024L * 1024L;
            var uploads = new List<FaceImageUpload>(files.Count);
            foreach (var file in files)
            {
                if (file.Length == 0)
                    return BadRequest(new { message = $"File '{file.FileName}' is empty." });
                if (file.Length > maxBytes)
                    return BadRequest(new { message = $"File '{file.FileName}' exceeds the {maxBytes / (1024 * 1024)} MB limit." });

                using var ms = new System.IO.MemoryStream();
                await file.CopyToAsync(ms, ct);
                uploads.Add(new FaceImageUpload
                {
                    FileName = file.FileName,
                    ContentType = file.ContentType,
                    Bytes = ms.ToArray()
                });
            }

            try
            {
                var result = await _faceClient.EnrollAsync(employeeId, uploads, source, ct);
                return Ok(result);
            }
            catch (FaceApiException ex)
            {
                return FaceError(ex);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode((int)HttpStatusCode.ServiceUnavailable,
                    new { message = "Face recognition service is unreachable.", detail = ex.Message });
            }
        }

        /// <summary>
        /// Returns how many face images are currently enrolled for an employee in FaceDB.
        /// </summary>
        [HttpGet("{EmployeeID}")]
        public async Task<IActionResult> GetEnrolledFaceCount(int EmployeeID, CancellationToken ct = default)
        {
            if (EmployeeID <= 0)
                return BadRequest(new { message = "EmployeeId is required." });
            if (_db.OrganizationScopeRestricted && !await _db.EmployeeInfo.AnyAsync(e => e.EmployeeID == EmployeeID, ct))
                return NotFound();
            try
            {
                var count = await _faceClient.GetPhotoCountAsync(EmployeeID, ct);
                return Ok(new { employeeId = EmployeeID, photoCount = count });
            }
            catch (FaceApiException ex)
            {
                return FaceError(ex);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode((int)HttpStatusCode.ServiceUnavailable,
                    new { message = "Face recognition service is unreachable.", detail = ex.Message });
            }
        }

        /// <summary>
        /// Removes all enrolled face images (and their search vectors) for an employee from FaceDB.
        /// </summary>
        [HttpDelete("{EmployeeID}")]
        public async Task<IActionResult> DeleteEnrolledFaces(int EmployeeID, CancellationToken ct = default)
        {
            if (EmployeeID <= 0)
                return BadRequest(new { message = "EmployeeId is required." });
            if (_db.OrganizationScopeRestricted && !await _db.EmployeeInfo.AnyAsync(e => e.EmployeeID == EmployeeID, ct))
                return NotFound();
            try
            {
                var removed = await _faceClient.DeleteAllAsync(EmployeeID, ct);
                return Ok(new { employeeId = EmployeeID, deleted = true, vectorsRemoved = removed });
            }
            catch (FaceApiException ex)
            {
                return FaceError(ex);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode((int)HttpStatusCode.ServiceUnavailable,
                    new { message = "Face recognition service is unreachable.", detail = ex.Message });
            }
        }

        /// <summary>
        /// Lightweight health probe for the Face Recognition service. Returns
        /// { online: true|false } so the UI can show a live status indicator.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> FaceServiceHealth(CancellationToken ct = default)
        {
            var online = await _faceClient.IsHealthyAsync(ct);
            return Ok(new { online });
        }

        /// <summary>
        /// Recognizes the most prominent face in an uploaded image against the
        /// enrolled employees in FaceDB. Returns the matched EmployeeID + confidence
        /// (or matched=false). Accepts multipart/form-data with a single file and an
        /// optional sourceType (cctv | manual | portal).
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> RecognizeFace(
            [FromForm] IFormFile file,
            [FromForm] string sourceType = "portal",
            CancellationToken ct = default)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "An image file is required." });

            var maxBytes = _config.GetValue("FaceApi:MaxImageSizeMB", 10) * 1024L * 1024L;
            if (file.Length > maxBytes)
                return BadRequest(new { message = $"File exceeds the {maxBytes / (1024 * 1024)} MB limit." });

            using var ms = new System.IO.MemoryStream();
            await file.CopyToAsync(ms, ct);
            var upload = new FaceImageUpload
            {
                FileName = file.FileName,
                ContentType = file.ContentType,
                Bytes = ms.ToArray()
            };

            try
            {
                var result = await _faceClient.RecognizeAsync(upload, sourceType, ct);
                if (_db.OrganizationScopeRestricted)
                {
                    var candidateIds = (result.Candidates ?? []).Select(c => c.EmployeeId).Append(result.EmployeeId).Where(id => id.HasValue).Select(id => id.Value).Distinct().ToArray();
                    var visibleIds = await _db.EmployeeInfo.Where(e => candidateIds.Contains(e.EmployeeID)).Select(e => e.EmployeeID).ToListAsync(ct);
                    result.Candidates = (result.Candidates ?? []).Where(c => c.EmployeeId.HasValue && visibleIds.Contains(c.EmployeeId.Value)).ToList();
                    if (!result.EmployeeId.HasValue || !visibleIds.Contains(result.EmployeeId.Value))
                        result = new FaceRecognizeResult { ProcessingMs = result.ProcessingMs, Threshold = result.Threshold, Candidates = result.Candidates };
                }
                // Record the search in history (best-effort; never fail the response).
                await LogFaceSearchAsync(upload, result);
                return Ok(result);
            }
            catch (FaceApiException ex)
            {
                // A 400 means the service found no usable face (e.g. low-quality
                // image). Still audit the attempt so it shows in search history.
                if (ex.StatusCode == HttpStatusCode.BadRequest)
                    await LogFaceSearchFailureAsync(upload, string.IsNullOrWhiteSpace(ex.Message)
                        ? "No face detected (low quality image)."
                        : ex.Message);
                return FaceError(ex);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode((int)HttpStatusCode.ServiceUnavailable,
                    new { message = "Face recognition service is unreachable.", detail = ex.Message });
            }
        }

        /// <summary>
        /// Persists one face-search audit row (matched + searcher snapshot + query image).
        /// Best-effort: any failure is swallowed so it never breaks the search response.
        /// </summary>
        private Task LogFaceSearchAsync(FaceImageUpload upload, FaceRecognizeResult result)
            => SaveFaceHistoryAsync(upload, result.Matched, result.Confidence, result.EmployeeId, note: null);

        /// <summary>
        /// Persists a face-search audit row for an attempt the face service rejected
        /// (e.g. 400 "no face detected" on a low-quality image). Recorded as unmatched
        /// with an explanatory <paramref name="note"/>. Best-effort.
        /// </summary>
        private Task LogFaceSearchFailureAsync(FaceImageUpload upload, string note)
            => SaveFaceHistoryAsync(upload, matched: false, confidence: 0d, matchedEmployeeId: null, note: note);

        private async Task SaveFaceHistoryAsync(FaceImageUpload upload, bool matched, double confidence, int? matchedEmployeeId, string note)
        {
            try
            {
                var userId = GetCurrentUserId() ?? "unknown";
                var entity = new FaceSearchHistory
                {
                    SearchedAt = DateTimeOffset.UtcNow,
                    QueryImage = upload.Bytes,
                    QueryImageContentType = string.IsNullOrWhiteSpace(upload.ContentType) ? "image/jpeg" : upload.ContentType,
                    IsMatched = matched,
                    Confidence = confidence,
                    Note = note,
                    SearchedByUserId = userId
                };

                // Matched person snapshot.
                if (matched && matchedEmployeeId.HasValue)
                {
                    var info = await mediator.Send(new GetEmployeeSearchInfo(matchedEmployeeId.Value));
                    entity.MatchedEmployeeId = matchedEmployeeId.Value;
                    entity.MatchedName = info?.FullNameEN;
                    entity.MatchedRank = info?.Rank;
                    entity.MatchedServiceId = info?.ServiceId;
                    entity.MatchedRabId = info?.RABID;
                }

                // Searcher snapshot (from IdentityUserMapping → employee).
                var mappings = await mediator.Send(new GetIdentityUserMappingDtos());
                var mine = mappings?.FirstOrDefault(m => m.UserId == userId);
                if (mine != null)
                {
                    entity.SearchedByName = mine.EmployeeName;
                    entity.SearchedByServiceId = mine.ServiceId;
                    if (mine.EmployeeId.HasValue)
                    {
                        var sinfo = await mediator.Send(new GetEmployeeSearchInfo(mine.EmployeeId.Value));
                        entity.SearchedByRank = sinfo?.Rank;
                        if (string.IsNullOrWhiteSpace(entity.SearchedByName)) entity.SearchedByName = sinfo?.FullNameEN;
                        if (string.IsNullOrWhiteSpace(entity.SearchedByServiceId)) entity.SearchedByServiceId = sinfo?.ServiceId;
                    }
                }

                await _faceHistory.SaveAsync(entity);
            }
            catch
            {
                // Auditing must not take down the recognition response.
            }
        }

        /// <summary>
        /// Returns the face-search history (global, most-recent first) with server-side
        /// pagination. Query: page_no (default 1), row_per_page (default 20). Image bytes
        /// are not included — fetch each via GetFaceSearchImage.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<object>> GetFaceSearchHistory([FromQuery] Pagination pg)
        {
            var page = pg?.page_no > 0 ? pg.page_no : 1;
            var rows = pg?.row_per_page > 0 ? pg.row_per_page : 20;

            var query = (await _faceHistory.FindAllAsync()).OrderByDescending(x => x.SearchedAt);
            var total = query.Count();
            var items = query
                .Skip((page - 1) * rows)
                .Take(rows)
                .Select(x => new
                {
                    id = x.FaceSearchHistoryID,
                    searchedAt = x.SearchedAt,
                    isMatched = x.IsMatched,
                    confidence = x.Confidence,
                    note = x.Note,
                    hasImage = x.QueryImage != null,
                    matchedEmployeeId = x.MatchedEmployeeId,
                    matchedName = x.MatchedName,
                    matchedRank = x.MatchedRank,
                    matchedServiceId = x.MatchedServiceId,
                    matchedRabId = x.MatchedRabId,
                    searchedByName = x.SearchedByName,
                    searchedByRank = x.SearchedByRank,
                    searchedByServiceId = x.SearchedByServiceId
                })
                .ToList();

            var retentionDays = _config.GetValue("FaceSearchHistory:RetentionDays", 30);
            if (retentionDays <= 0) retentionDays = 30;

            var totalPages = total == 0 ? 0 : (int)Math.Ceiling(total / (double)rows);
            return Ok(new { datalist = items, pages = new { Rows = total, TotalPages = totalPages }, retentionDays });
        }

        /// <summary>
        /// Streams the query image for one face-search history row.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFaceSearchImage(long id)
        {
            var row = (await _faceHistory.FindByConditionAsync(x => x.FaceSearchHistoryID == id)).FirstOrDefault();
            if (row?.QueryImage == null || row.QueryImage.Length == 0)
                return NotFound();
            return File(row.QueryImage, string.IsNullOrWhiteSpace(row.QueryImageContentType) ? "image/jpeg" : row.QueryImageContentType);
        }

        /// <summary>
        /// Deletes a single enrolled face photo (and its search vector) from FaceDB.
        /// Query: employeeId, photoId.
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> DeleteEnrolledFace(
            [FromQuery] int employeeId, [FromQuery] string photoId, CancellationToken ct = default)
        {
            if (employeeId <= 0 || string.IsNullOrWhiteSpace(photoId))
                return BadRequest(new { message = "employeeId and photoId are required." });
            if (_db.OrganizationScopeRestricted && !await _db.EmployeeInfo.AnyAsync(e => e.EmployeeID == employeeId, ct))
                return NotFound();
            try
            {
                await _faceClient.DeletePhotoAsync(employeeId, photoId, ct);
                return Ok(new { employeeId, photoId, deleted = true });
            }
            catch (FaceApiException ex)
            {
                return FaceError(ex);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode((int)HttpStatusCode.ServiceUnavailable,
                    new { message = "Face recognition service is unreachable.", detail = ex.Message });
            }
        }

        /// <summary>
        /// Lists the enrolled face photos (metadata only) for an employee in FaceDB.
        /// Each item has a photoId usable with GetEnrolledFaceImage.
        /// </summary>
        [HttpGet("{EmployeeID}")]
        public async Task<IActionResult> GetEnrolledFacePhotos(int EmployeeID, CancellationToken ct = default)
        {
            if (EmployeeID <= 0)
                return BadRequest(new { message = "EmployeeId is required." });
            if (_db.OrganizationScopeRestricted && !await _db.EmployeeInfo.AnyAsync(e => e.EmployeeID == EmployeeID, ct))
                return NotFound();
            try
            {
                var photos = await _faceClient.ListPhotosAsync(EmployeeID, ct);
                return Ok(photos);
            }
            catch (FaceApiException ex)
            {
                return FaceError(ex);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode((int)HttpStatusCode.ServiceUnavailable,
                    new { message = "Face recognition service is unreachable.", detail = ex.Message });
            }
        }

        /// <summary>
        /// Streams a single enrolled face image's bytes for display.
        /// Query: employeeId, photoId.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetEnrolledFaceImage(
            [FromQuery] int employeeId, [FromQuery] string photoId, CancellationToken ct = default)
        {
            if (employeeId <= 0 || string.IsNullOrWhiteSpace(photoId))
                return BadRequest(new { message = "employeeId and photoId are required." });
            if (_db.OrganizationScopeRestricted && !await _db.EmployeeInfo.AnyAsync(e => e.EmployeeID == employeeId, ct))
                return NotFound();
            try
            {
                var (bytes, contentType) = await _faceClient.GetPhotoImageAsync(employeeId, photoId, ct);
                if (bytes == null || bytes.Length == 0)
                    return NotFound();
                return File(bytes, contentType);
            }
            catch (FaceApiException ex)
            {
                return FaceError(ex);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode((int)HttpStatusCode.ServiceUnavailable,
                    new { message = "Face recognition service is unreachable.", detail = ex.Message });
            }
        }
    }

    public class SetIsSendingNotesheetStatusRequest
    {
        public int EmployeeId { get; set; }
        public string IsSendingNotesheetStatus { get; set; }
        public string SendingRemark { get; set; }
        public string SendingRemarkType { get; set; }
    }

    public class EmployeeSendingItemRequest
    {
        public int EmployeeId { get; set; }
        public string InterPostingRemark { get; set; }
        public string InterPostingRemarkType { get; set; }
    }

    public class SetBulkIsSendingNotesheetStatusRequest
    {
        public List<EmployeeSendingItemRequest> Employees { get; set; }
        public string IsSendingNotesheetStatus { get; set; }
    }

    public class UpdatePostingStatusRequest
    {
        public List<int> EmployeeIds { get; set; }
        public string PostingStatus { get; set; }
    }
}

