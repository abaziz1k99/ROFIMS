using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Queries.Reports;
using ViewModels;

namespace Controllers;

[Authorize(AuthenticationSchemes = "Bearer")]
[Route("rab/api/[controller]/[action]")]
[ApiController]
public class DynamicReportController : ControllerBase
{
    private readonly IMediator _mediator;

    public DynamicReportController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Returns the field catalog the dynamic-report frontend uses to build
    /// its column picker and filter builder. Static today (no per-user
    /// scoping); cacheable for the session.
    /// </summary>
    [HttpGet]
    public ActionResult<object> GetFields()
    {
        var fields = ReportFieldRegistry.GetAllFields()
            .OrderBy(f => f.SortOrder)
            .Select(f => new
            {
                fieldKey         = f.FieldKey,
                displayLabel     = f.DisplayLabel,
                displayLabelBN   = f.DisplayLabelBN,
                fieldType        = f.FieldType.ToString(),
                group            = f.Group,
                renderHint       = f.RenderHint,
                codeType         = f.CodeType,
                underlyingFields = f.UnderlyingFields,
                defaultVisible   = f.DefaultVisible,
                sortOrder        = f.SortOrder,
            });
        return Ok(fields);
    }

    /// <summary>
    /// Returns the family-report field catalog. Distinct from
    /// <see cref="GetFields"/> because family-occupation has additional
    /// family-specific fields (relation, occupation, familyMemberName).
    /// </summary>
    [HttpGet]
    public ActionResult<object> GetFamilyFields()
    {
        var fields = FamilyReportFieldRegistry.GetAllFields()
            .OrderBy(f => f.SortOrder)
            .Select(f => new
            {
                fieldKey         = f.FieldKey,
                displayLabel     = f.DisplayLabel,
                displayLabelBN   = f.DisplayLabelBN,
                fieldType        = f.FieldType.ToString(),
                group            = f.Group,
                renderHint       = f.RenderHint,
                codeType         = f.CodeType,
                underlyingFields = f.UnderlyingFields,
                defaultVisible   = f.DefaultVisible,
                sortOrder        = f.SortOrder,
            });
        return Ok(fields);
    }

    /// <summary>
    /// Runs the dynamic employee report. Pagination is required; an empty
    /// Columns list falls back to <c>ReportFieldRegistry.GetDefaultVisible()</c>.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<object>> EmployeeOverview([FromBody] DynamicReportRequest request)
    {
        if (request?.Pagination == null)
            return BadRequest("Pagination is required.");

        var result = await _mediator.Send(new GetDynamicEmployeeReport(request, GetCurrentUserId()));
        var pg = request.Pagination;
        var totalPages = result.TotalCount == 0
            ? 0
            : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);

        return Ok(new
        {
            datalist = result.Items,
            columns  = result.Columns,
            pages    = new { Rows = result.TotalCount, TotalPages = totalPages },
            accessibleScope = new
            {
                rabUnitIds          = result.AccessibleRabUnitIds,
                memberTypeIds       = result.AccessibleMemberTypeIds,
                orgScopeRestricted  = result.OrgScopeRestricted,
            }
        });
    }

    /// <summary>
    /// Per-employee dynamic report — one row per employee. Same field
    /// registry as <see cref="EmployeeOverview"/>, but reads from
    /// vw_DynamicReportEmployeeBase so multi-address employees aren't
    /// duplicated. Use this for every employee-overview report (Member
    /// Appointment, Course, Education, …) where the address-row
    /// cardinality of EmployeeOverview is undesirable.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<object>> EmployeeBaseOverview([FromBody] DynamicReportRequest request)
    {
        if (request?.Pagination == null)
            return BadRequest("Pagination is required.");

        var result = await _mediator.Send(new GetDynamicEmployeeBaseReport(request, GetCurrentUserId()));
        var pg = request.Pagination;
        var totalPages = result.TotalCount == 0
            ? 0
            : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);

        return Ok(new
        {
            datalist = result.Items,
            columns  = result.Columns,
            pages    = new { Rows = result.TotalCount, TotalPages = totalPages },
            accessibleScope = new
            {
                rabUnitIds              = result.AccessibleRabUnitIds,
                memberTypeIds           = result.AccessibleMemberTypeIds,
                orgScopeRestricted      = result.OrgScopeRestricted,
                unrestrictedHasMatches  = result.UnrestrictedHasMatches,
            }
        });
    }

    /// <summary>
    /// Returns the course-report field catalog.
    /// </summary>
    [HttpGet]
    public ActionResult<object> GetCourseFields()
    {
        var fields = CourseReportFieldRegistry.GetAllFields()
            .OrderBy(f => f.SortOrder)
            .Select(f => new
            {
                fieldKey         = f.FieldKey,
                displayLabel     = f.DisplayLabel,
                displayLabelBN   = f.DisplayLabelBN,
                fieldType        = f.FieldType.ToString(),
                group            = f.Group,
                renderHint       = f.RenderHint,
                codeType         = f.CodeType,
                underlyingFields = f.UnderlyingFields,
                defaultVisible   = f.DefaultVisible,
                sortOrder        = f.SortOrder,
            });
        return Ok(fields);
    }

    /// <summary>
    /// Course-cardinality dynamic report — one row per (employee × course).
    /// Backs the standalone Course report under individual-reports where
    /// the user searches by RAB ID / Service ID / NID and sees every
    /// course the matching employee(s) have completed.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<object>> EmployeeCourseOverview([FromBody] DynamicReportRequest request)
    {
        if (request?.Pagination == null)
            return BadRequest("Pagination is required.");

        var result = await _mediator.Send(new GetDynamicEmployeeCourseReport(request, GetCurrentUserId()));
        var pg = request.Pagination;
        var totalPages = result.TotalCount == 0
            ? 0
            : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);

        return Ok(new
        {
            datalist = result.Items,
            columns  = result.Columns,
            pages    = new { Rows = result.TotalCount, TotalPages = totalPages },
            accessibleScope = new
            {
                rabUnitIds          = result.AccessibleRabUnitIds,
                memberTypeIds       = result.AccessibleMemberTypeIds,
                orgScopeRestricted  = result.OrgScopeRestricted,
            }
        });
    }

    /// <summary>
    /// Returns the education-report field catalog.
    /// </summary>
    [HttpGet]
    public ActionResult<object> GetEducationFields()
    {
        var fields = EducationReportFieldRegistry.GetAllFields()
            .OrderBy(f => f.SortOrder)
            .Select(f => new
            {
                fieldKey         = f.FieldKey,
                displayLabel     = f.DisplayLabel,
                displayLabelBN   = f.DisplayLabelBN,
                fieldType        = f.FieldType.ToString(),
                group            = f.Group,
                renderHint       = f.RenderHint,
                codeType         = f.CodeType,
                underlyingFields = f.UnderlyingFields,
                defaultVisible   = f.DefaultVisible,
                sortOrder        = f.SortOrder,
            });
        return Ok(fields);
    }

    /// <summary>
    /// Education-cardinality dynamic report — one row per (employee ×
    /// education record). Backs the Individual Personnel → Education
    /// report where the user searches by RAB ID / Service ID / NID and
    /// sees every education record the matching employee has.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<object>> EmployeeEducationOverview([FromBody] DynamicReportRequest request)
    {
        if (request?.Pagination == null)
            return BadRequest("Pagination is required.");

        var result = await _mediator.Send(new GetDynamicEmployeeEducationReport(request, GetCurrentUserId()));
        var pg = request.Pagination;
        var totalPages = result.TotalCount == 0
            ? 0
            : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);

        return Ok(new
        {
            datalist = result.Items,
            columns  = result.Columns,
            pages    = new { Rows = result.TotalCount, TotalPages = totalPages },
            accessibleScope = new
            {
                rabUnitIds          = result.AccessibleRabUnitIds,
                memberTypeIds       = result.AccessibleMemberTypeIds,
                orgScopeRestricted  = result.OrgScopeRestricted,
            }
        });
    }

    /// <summary>
    /// Runs the dynamic family-occupation report — one row per family member.
    /// Same access-scope semantics as EmployeeOverview (org-tree closure +
    /// member-type allowlist). Field catalog comes from
    /// <see cref="FamilyReportFieldRegistry"/>; empty Columns falls back to
    /// that registry's defaults.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<object>> FamilyMemberOverview([FromBody] DynamicReportRequest request)
    {
        if (request?.Pagination == null)
            return BadRequest("Pagination is required.");

        var result = await _mediator.Send(new GetDynamicFamilyReport(request, GetCurrentUserId()));
        var pg = request.Pagination;
        var totalPages = result.TotalCount == 0
            ? 0
            : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);

        return Ok(new
        {
            datalist = result.Items,
            columns  = result.Columns,
            pages    = new { Rows = result.TotalCount, TotalPages = totalPages },
            accessibleScope = new
            {
                rabUnitIds          = result.AccessibleRabUnitIds,
                memberTypeIds       = result.AccessibleMemberTypeIds,
                orgScopeRestricted  = result.OrgScopeRestricted,
            }
        });
    }

    /// <summary>
    /// Returns the Death Member report field catalog (employee fields +
    /// deceased-specific dateOfDeath / deceasedReason / lastUnit).
    /// </summary>
    [HttpGet]
    public ActionResult<object> GetDeceasedFields()
    {
        var fields = DeceasedReportFieldRegistry.GetAllFields()
            .OrderBy(f => f.SortOrder)
            .Select(f => new
            {
                fieldKey         = f.FieldKey,
                displayLabel     = f.DisplayLabel,
                displayLabelBN   = f.DisplayLabelBN,
                fieldType        = f.FieldType.ToString(),
                group            = f.Group,
                renderHint       = f.RenderHint,
                codeType         = f.CodeType,
                underlyingFields = f.UnderlyingFields,
                defaultVisible   = f.DefaultVisible,
                sortOrder        = f.SortOrder,
            });
        return Ok(fields);
    }

    /// <summary>
    /// Deceased-cardinality dynamic report — one row per deceased member.
    /// Reads from vw_DynamicReportDeceased (the 'Deceased' present-status
    /// filter is baked into the view). Org-tree + member-type scoping applies,
    /// resolved via the deceased most-recent-placement resolver.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<object>> DeceasedOverview([FromBody] DynamicReportRequest request)
    {
        if (request?.Pagination == null)
            return BadRequest("Pagination is required.");

        var result = await _mediator.Send(new GetDynamicDeceasedReport(request, GetCurrentUserId()));
        var pg = request.Pagination;
        var totalPages = result.TotalCount == 0
            ? 0
            : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);

        return Ok(new
        {
            datalist = result.Items,
            columns  = result.Columns,
            pages    = new { Rows = result.TotalCount, TotalPages = totalPages },
            accessibleScope = new
            {
                rabUnitIds              = result.AccessibleRabUnitIds,
                memberTypeIds           = result.AccessibleMemberTypeIds,
                orgScopeRestricted      = result.OrgScopeRestricted,
                unrestrictedHasMatches  = result.UnrestrictedHasMatches,
            }
        });
    }

    /// <summary>
    /// Returns the long-stay family field catalog (shared by "Stay over (N)
    /// Years" and "Stay After Reliever Joined").
    /// </summary>
    [HttpGet]
    public ActionResult<object> GetLongStayFields()
    {
        var fields = LongStayReportFieldRegistry.GetAllFields()
            .OrderBy(f => f.SortOrder)
            .Select(f => new
            {
                fieldKey         = f.FieldKey,
                displayLabel     = f.DisplayLabel,
                displayLabelBN   = f.DisplayLabelBN,
                fieldType        = f.FieldType.ToString(),
                group            = f.Group,
                renderHint       = f.RenderHint,
                codeType         = f.CodeType,
                underlyingFields = f.UnderlyingFields,
                defaultVisible   = f.DefaultVisible,
                sortOrder        = f.SortOrder,
            });
        return Ok(fields);
    }

    /// <summary>
    /// Long-stay-cardinality dynamic report (one row per employee). Backs both
    /// "Stay over (N) Years" (MinStayValue + MinStayUnit) and "Stay After
    /// Reliever Joined" (RelieverJoinedOnly) — the request carries the filter.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<object>> LongStayOverview([FromBody] DynamicReportRequest request)
    {
        if (request?.Pagination == null)
            return BadRequest("Pagination is required.");

        var result = await _mediator.Send(new GetDynamicLongStayReport(request, GetCurrentUserId()));
        var pg = request.Pagination;
        var totalPages = result.TotalCount == 0
            ? 0
            : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);

        return Ok(new
        {
            datalist = result.Items,
            columns  = result.Columns,
            pages    = new { Rows = result.TotalCount, TotalPages = totalPages },
            accessibleScope = new
            {
                rabUnitIds          = result.AccessibleRabUnitIds,
                memberTypeIds       = result.AccessibleMemberTypeIds,
                orgScopeRestricted  = result.OrgScopeRestricted,
            }
        });
    }

    /// <summary>
    /// Returns the near-home report field catalog ("Members Posted Near Home /
    /// Wife District", report #10).
    /// </summary>
    [HttpGet]
    public ActionResult<object> GetNearHomeFields()
    {
        var fields = NearHomeReportFieldRegistry.GetAllFields()
            .OrderBy(f => f.SortOrder)
            .Select(f => new
            {
                fieldKey         = f.FieldKey,
                displayLabel     = f.DisplayLabel,
                displayLabelBN   = f.DisplayLabelBN,
                fieldType        = f.FieldType.ToString(),
                group            = f.Group,
                renderHint       = f.RenderHint,
                codeType         = f.CodeType,
                underlyingFields = f.UnderlyingFields,
                defaultVisible   = f.DefaultVisible,
                sortOrder        = f.SortOrder,
            });
        return Ok(fields);
    }

    /// <summary>
    /// Near-home dynamic report (one row per employee). Lists presently-serving
    /// members whose serving unit's AOR district list contains their own home
    /// district OR their wife's present district. Cascaded member filters
    /// (Mother Org → Rank, Corps → Trade, Member Type, RAB Unit) ride on the
    /// request's Criteria. Defaults to currently-serving members.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<object>> NearHomeOverview([FromBody] DynamicReportRequest request)
    {
        if (request?.Pagination == null)
            return BadRequest("Pagination is required.");

        var result = await _mediator.Send(new GetDynamicNearHomeReport(request, GetCurrentUserId()));
        var pg = request.Pagination;
        var totalPages = result.TotalCount == 0
            ? 0
            : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);

        return Ok(new
        {
            datalist = result.Items,
            columns  = result.Columns,
            pages    = new { Rows = result.TotalCount, TotalPages = totalPages },
            accessibleScope = new
            {
                rabUnitIds          = result.AccessibleRabUnitIds,
                memberTypeIds       = result.AccessibleMemberTypeIds,
                orgScopeRestricted  = result.OrgScopeRestricted,
            }
        });
    }

    /// <summary>
    /// Returns the joining-leave report field catalog ("Members on Joining
    /// Leave", report #15).
    /// </summary>
    [HttpGet]
    public ActionResult<object> GetJoiningLeaveFields()
    {
        var fields = JoiningLeaveReportFieldRegistry.GetAllFields()
            .OrderBy(f => f.SortOrder)
            .Select(f => new
            {
                fieldKey         = f.FieldKey,
                displayLabel     = f.DisplayLabel,
                displayLabelBN   = f.DisplayLabelBN,
                fieldType        = f.FieldType.ToString(),
                group            = f.Group,
                renderHint       = f.RenderHint,
                codeType         = f.CodeType,
                underlyingFields = f.UnderlyingFields,
                defaultVisible   = f.DefaultVisible,
                sortOrder        = f.SortOrder,
            });
        return Ok(fields);
    }

    /// <summary>
    /// Joining-leave dynamic report (one row per movement × member). Lists
    /// members on joining leave (defaults to those currently on leave). Cascaded
    /// member filters ride on the request's Criteria; JoiningLeaveDateFrom /
    /// JoiningLeaveDateTo narrow the leave window.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<object>> JoiningLeaveOverview([FromBody] DynamicReportRequest request)
    {
        if (request?.Pagination == null)
            return BadRequest("Pagination is required.");

        var result = await _mediator.Send(new GetDynamicJoiningLeaveReport(request, GetCurrentUserId()));
        var pg = request.Pagination;
        var totalPages = result.TotalCount == 0
            ? 0
            : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);

        return Ok(new
        {
            datalist = result.Items,
            columns  = result.Columns,
            pages    = new { Rows = result.TotalCount, TotalPages = totalPages },
            accessibleScope = new
            {
                rabUnitIds          = result.AccessibleRabUnitIds,
                memberTypeIds       = result.AccessibleMemberTypeIds,
                orgScopeRestricted  = result.OrgScopeRestricted,
            }
        });
    }

    /// <summary>
    /// Returns the movement report field catalog ("Members on Movement").
    /// </summary>
    [HttpGet]
    public ActionResult<object> GetMovementFields()
    {
        var fields = MovementReportFieldRegistry.GetAllFields()
            .OrderBy(f => f.SortOrder)
            .Select(f => new
            {
                fieldKey         = f.FieldKey,
                displayLabel     = f.DisplayLabel,
                displayLabelBN   = f.DisplayLabelBN,
                fieldType        = f.FieldType.ToString(),
                group            = f.Group,
                renderHint       = f.RenderHint,
                codeType         = f.CodeType,
                underlyingFields = f.UnderlyingFields,
                defaultVisible   = f.DefaultVisible,
                sortOrder        = f.SortOrder,
            });
        return Ok(fields);
    }

    /// <summary>
    /// Movement dynamic report (one row per movement × member). Lists members
    /// on movement (defaults to those not yet returned). Cascaded member filters
    /// ride on the request's Criteria; MovementType / MoveOrderType /
    /// MovementReasonId / DestinedRABUnitId / MovementReturnedFilter narrow the
    /// set and MovementDateFrom / MovementDateTo bound the release-date window.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<object>> MovementOverview([FromBody] DynamicReportRequest request)
    {
        if (request?.Pagination == null)
            return BadRequest("Pagination is required.");

        var result = await _mediator.Send(new GetDynamicMovementReport(request, GetCurrentUserId()));
        var pg = request.Pagination;
        var totalPages = result.TotalCount == 0
            ? 0
            : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);

        return Ok(new
        {
            datalist = result.Items,
            columns  = result.Columns,
            pages    = new { Rows = result.TotalCount, TotalPages = totalPages },
            accessibleScope = new
            {
                rabUnitIds          = result.AccessibleRabUnitIds,
                memberTypeIds       = result.AccessibleMemberTypeIds,
                orgScopeRestricted  = result.OrgScopeRestricted,
            }
        });
    }

    /// <summary>
    /// Returns the leave report field catalog ("Members on Leave",
    /// leave-application / history).
    /// </summary>
    [HttpGet]
    public ActionResult<object> GetLeaveFields()
    {
        var fields = LeaveReportFieldRegistry.GetAllFields()
            .OrderBy(f => f.SortOrder)
            .Select(f => new
            {
                fieldKey         = f.FieldKey,
                displayLabel     = f.DisplayLabel,
                displayLabelBN   = f.DisplayLabelBN,
                fieldType        = f.FieldType.ToString(),
                group            = f.Group,
                renderHint       = f.RenderHint,
                codeType         = f.CodeType,
                underlyingFields = f.UnderlyingFields,
                defaultVisible   = f.DefaultVisible,
                sortOrder        = f.SortOrder,
            });
        return Ok(fields);
    }

    /// <summary>
    /// Leave dynamic report (one row per approved LeaveApplication). Lists
    /// members on leave (defaults to those currently on leave). Cascaded member
    /// filters ride on the request's Criteria; LeaveDateFrom / LeaveDateTo narrow
    /// the leave window; a leaveType criterion filters by leave type.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<object>> LeaveOverview([FromBody] DynamicReportRequest request)
    {
        if (request?.Pagination == null)
            return BadRequest("Pagination is required.");

        var result = await _mediator.Send(new GetDynamicLeaveReport(request, GetCurrentUserId()));
        var pg = request.Pagination;
        var totalPages = result.TotalCount == 0
            ? 0
            : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);

        return Ok(new
        {
            datalist = result.Items,
            columns  = result.Columns,
            pages    = new { Rows = result.TotalCount, TotalPages = totalPages },
            accessibleScope = new
            {
                rabUnitIds          = result.AccessibleRabUnitIds,
                memberTypeIds       = result.AccessibleMemberTypeIds,
                orgScopeRestricted  = result.OrgScopeRestricted,
            }
        });
    }

    /// <summary>
    /// Returns the punishment report field catalog ("Punishment Report", #23).
    /// </summary>
    [HttpGet]
    public ActionResult<object> GetPunishmentFields()
    {
        var fields = PunishmentReportFieldRegistry.GetAllFields()
            .OrderBy(f => f.SortOrder)
            .Select(f => new
            {
                fieldKey         = f.FieldKey,
                displayLabel     = f.DisplayLabel,
                displayLabelBN   = f.DisplayLabelBN,
                fieldType        = f.FieldType.ToString(),
                group            = f.Group,
                renderHint       = f.RenderHint,
                codeType         = f.CodeType,
                underlyingFields = f.UnderlyingFields,
                defaultVisible   = f.DefaultVisible,
                sortOrder        = f.SortOrder,
            });
        return Ok(fields);
    }

    /// <summary>
    /// Punishment dynamic report (one row per employee × discipline record).
    /// Cascaded member filters ride on the request's Criteria, plus RAB / MO
    /// punishment-date ranges (punishmentDate / punishmentDateMo DateRange
    /// criteria). Member-type access scope is NOT applied.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<object>> PunishmentOverview([FromBody] DynamicReportRequest request)
    {
        if (request?.Pagination == null)
            return BadRequest("Pagination is required.");

        var result = await _mediator.Send(new GetDynamicPunishmentReport(request, GetCurrentUserId()));
        var pg = request.Pagination;
        var totalPages = result.TotalCount == 0
            ? 0
            : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);

        return Ok(new
        {
            datalist = result.Items,
            columns  = result.Columns,
            pages    = new { Rows = result.TotalCount, TotalPages = totalPages },
            accessibleScope = new
            {
                rabUnitIds          = result.AccessibleRabUnitIds,
                memberTypeIds       = result.AccessibleMemberTypeIds,
                orgScopeRestricted  = result.OrgScopeRestricted,
            }
        });
    }

    /// <summary>
    /// Returns the present-status report field catalog (overall present-status).
    /// </summary>
    [HttpGet]
    public ActionResult<object> GetPresentStatusFields()
    {
        var fields = PresentStatusReportFieldRegistry.GetAllFields()
            .OrderBy(f => f.SortOrder)
            .Select(f => new
            {
                fieldKey         = f.FieldKey,
                displayLabel     = f.DisplayLabel,
                displayLabelBN   = f.DisplayLabelBN,
                fieldType        = f.FieldType.ToString(),
                group            = f.Group,
                renderHint       = f.RenderHint,
                codeType         = f.CodeType,
                underlyingFields = f.UnderlyingFields,
                defaultVisible   = f.DefaultVisible,
                sortOrder        = f.SortOrder,
            });
        return Ok(fields);
    }

    /// <summary>
    /// Overall present-status dynamic report (one row per member, latest status).
    /// The selected status rides on PresentStatusTypeFilter (null/empty = all);
    /// cascaded member filters ride on the request's Criteria.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<object>> PresentStatusOverview([FromBody] DynamicReportRequest request)
    {
        if (request?.Pagination == null)
            return BadRequest("Pagination is required.");

        var result = await _mediator.Send(new GetDynamicPresentStatusReport(request, GetCurrentUserId()));
        var pg = request.Pagination;
        var totalPages = result.TotalCount == 0
            ? 0
            : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);

        return Ok(new
        {
            datalist = result.Items,
            columns  = result.Columns,
            pages    = new { Rows = result.TotalCount, TotalPages = totalPages },
            accessibleScope = new
            {
                rabUnitIds          = result.AccessibleRabUnitIds,
                memberTypeIds       = result.AccessibleMemberTypeIds,
                orgScopeRestricted  = result.OrgScopeRestricted,
            }
        });
    }

    /// <summary>Returns the rank-wise report field catalog.</summary>
    [HttpGet]
    public ActionResult<object> GetRankWiseFields()
    {
        var fields = RankWiseReportFieldRegistry.GetAllFields()
            .OrderBy(f => f.SortOrder)
            .Select(f => new
            {
                fieldKey         = f.FieldKey,
                displayLabel     = f.DisplayLabel,
                displayLabelBN   = f.DisplayLabelBN,
                fieldType        = f.FieldType.ToString(),
                group            = f.Group,
                renderHint       = f.RenderHint,
                codeType         = f.CodeType,
                underlyingFields = f.UnderlyingFields,
                defaultVisible   = f.DefaultVisible,
                sortOrder        = f.SortOrder,
            });
        return Ok(fields);
    }

    /// <summary>
    /// Rank-wise dynamic report (one row per employee). The frontend requires a
    /// single Mother Org + Rank (passed via Criteria); other member filters are
    /// optional. Defaults to currently-serving members.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<object>> RankWiseOverview([FromBody] DynamicReportRequest request)
    {
        if (request?.Pagination == null)
            return BadRequest("Pagination is required.");

        var result = await _mediator.Send(new GetDynamicRankWiseReport(request, GetCurrentUserId()));
        var pg = request.Pagination;
        var totalPages = result.TotalCount == 0
            ? 0
            : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);

        return Ok(new
        {
            datalist = result.Items,
            columns  = result.Columns,
            pages    = new { Rows = result.TotalCount, TotalPages = totalPages },
            accessibleScope = new
            {
                rabUnitIds          = result.AccessibleRabUnitIds,
                memberTypeIds       = result.AccessibleMemberTypeIds,
                orgScopeRestricted  = result.OrgScopeRestricted,
            }
        });
    }

    /// <summary>
    /// Returns the unit-duration report field catalog (per-stint).
    /// </summary>
    [HttpGet]
    public ActionResult<object> GetUnitDurationFields()
    {
        var fields = UnitDurationReportFieldRegistry.GetAllFields()
            .OrderBy(f => f.SortOrder)
            .Select(f => new
            {
                fieldKey         = f.FieldKey,
                displayLabel     = f.DisplayLabel,
                displayLabelBN   = f.DisplayLabelBN,
                fieldType        = f.FieldType.ToString(),
                group            = f.Group,
                renderHint       = f.RenderHint,
                codeType         = f.CodeType,
                underlyingFields = f.UnderlyingFields,
                defaultVisible   = f.DefaultVisible,
                sortOrder        = f.SortOrder,
            });
        return Ok(fields);
    }

    /// <summary>
    /// Unit-duration-cardinality dynamic report — one row per posting stint.
    /// Requires StintUnitId on the request; optional overlap window via
    /// StintOverlapFrom / StintOverlapTo.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<object>> UnitDurationOverview([FromBody] DynamicReportRequest request)
    {
        if (request?.Pagination == null)
            return BadRequest("Pagination is required.");

        var result = await _mediator.Send(new GetDynamicUnitDurationReport(request, GetCurrentUserId()));
        var pg = request.Pagination;
        var totalPages = result.TotalCount == 0
            ? 0
            : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);

        return Ok(new
        {
            datalist = result.Items,
            columns  = result.Columns,
            pages    = new { Rows = result.TotalCount, TotalPages = totalPages },
            accessibleScope = new
            {
                rabUnitIds          = result.AccessibleRabUnitIds,
                memberTypeIds       = result.AccessibleMemberTypeIds,
                orgScopeRestricted  = result.OrgScopeRestricted,
            }
        });
    }

    /// <summary>Returns the RFTS-completion report field catalog.</summary>
    [HttpGet]
    public ActionResult<object> GetRftsFields()
    {
        var fields = RftsReportFieldRegistry.GetAllFields()
            .OrderBy(f => f.SortOrder)
            .Select(f => new
            {
                fieldKey         = f.FieldKey,
                displayLabel     = f.DisplayLabel,
                displayLabelBN   = f.DisplayLabelBN,
                fieldType        = f.FieldType.ToString(),
                group            = f.Group,
                renderHint       = f.RenderHint,
                codeType         = f.CodeType,
                underlyingFields = f.UnderlyingFields,
                defaultVisible   = f.DefaultVisible,
                sortOrder        = f.SortOrder,
            });
        return Ok(fields);
    }

    /// <summary>
    /// RFTS-completion dynamic report — one row per employee. Completed /
    /// NotCompleted toggle + course-window filters ride on the request; the
    /// latest-RFTS-course columns are computed server-side. Member-type scope
    /// only (no org-tree), matching the legacy report.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<object>> RftsOverview([FromBody] DynamicReportRequest request)
    {
        if (request?.Pagination == null)
            return BadRequest("Pagination is required.");

        var result = await _mediator.Send(new GetDynamicRftsReport(request, GetCurrentUserId()));
        var pg = request.Pagination;
        var totalPages = result.TotalCount == 0
            ? 0
            : (int)Math.Ceiling(result.TotalCount / (double)pg.row_per_page);

        return Ok(new
        {
            datalist = result.Items,
            columns  = result.Columns,
            pages    = new { Rows = result.TotalCount, TotalPages = totalPages },
            accessibleScope = new
            {
                rabUnitIds          = result.AccessibleRabUnitIds,
                memberTypeIds       = result.AccessibleMemberTypeIds,
                orgScopeRestricted  = result.OrgScopeRestricted,
            }
        });
    }

    private string GetCurrentUserId()
    {
        return User?.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/userdata")?.Value
            ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? User?.FindFirst("sub")?.Value
            ?? User?.FindFirst("Id")?.Value;
    }
}
