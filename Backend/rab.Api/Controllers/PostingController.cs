using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Commands.Posting;
using Commands.PostingReceive;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Queries.Posting;
using Queries.PostingReceive;
using Queries.IdentityUserMapping;
using rab.Model.Enums;
using rab.Models;
using ViewModels;

namespace Controllers;

[Authorize(AuthenticationSchemes = "Bearer")]
[Route("rab/api/[controller]/[action]")]
[ApiController]
    public class PostingController : ControllerBase
{
    private readonly IMediator _mediator;

    public PostingController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ResultViewModel> AddToDraftNewPostingList([FromBody] AddToDraftNewPostingListRequest request)
    {
        return await _mediator.Send(request);
    }

    [HttpPost]
    public async Task<CreateDraftNewPostingNoteSheetResponse> CreateDraftNewPostingNoteSheet([FromBody] CreateDraftNewPostingNoteSheetRequest request)
    {
        return await _mediator.Send(request);
    }

    [HttpGet]
    public async Task<List<DraftPostingListDto>> GetDraftNewPostingLists()
    {
        return await _mediator.Send(new GetDraftNewPostingListsRequest());
    }

    [HttpGet]
    public async Task<List<DraftPostingNoteSheetDto>> GetDraftNewPostingNoteSheets([FromQuery] string postingType = "New", [FromQuery] string status = null)
    {
        return await _mediator.Send(new GetDraftNewPostingNoteSheetsRequest(postingType, status));
    }

    [HttpGet("{id:int}")]
    public async Task<DraftPostingNoteSheetDto> GetDraftPostingNoteSheetById(int id)
    {
        return await _mediator.Send(new GetDraftPostingNoteSheetByIdRequest(id));
    }

    [HttpPost]
    public async Task<List<EmployeePostingFlowStatusDto>> GetEmployeePostingFlowStatus([FromBody] GetEmployeePostingFlowStatusRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>Get detailed posting processing status (New + Inter) for a single employee.</summary>
    [HttpGet("{employeeId:int}")]
    public async Task<ActionResult<EmployeePostingProcessingStatusDto>> GetEmployeePostingProcessingStatus(int employeeId)
    {
        var result = await _mediator.Send(new GetEmployeePostingProcessingStatusRequest(employeeId));
        return Ok(result);
    }

    /// <summary>Save Draft New Posting: creates master + details and sets IsSendingNotesheetStatus to draftPosting for selected employees.</summary>
    [HttpPost]
    public async Task<ResultViewModel> SaveDraftNewPosting([FromBody] CreateDraftNewPostingRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>Add employees to an existing Draft Posting (New or Inter). Employees must have IsSendingNotesheetStatus = 'draft'.</summary>
    [HttpPost]
    public async Task<ResultViewModel> AddDraftPostingDetail([FromBody] AddDraftPostingDetailRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>List all Draft New Posting masters (for Add Draft New Posting page).</summary>
    [HttpGet]
    public async Task<ActionResult<List<DraftPostingMasterDto>>> GetDraftNewPostingMasters()
    {
        var list = await _mediator.Send(new GetDraftNewPostingMastersRequest());
        return Ok(list);
    }

    /// <summary>Get single Draft New Posting by id with details (for Edit).</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<DraftPostingMasterWithDetailsDto>> GetDraftNewPostingById(int id)
    {
        var draft = await _mediator.Send(new GetDraftNewPostingByIdRequest(id));
        if (draft == null) return NotFound();
        return Ok(draft);
    }

    /// <summary>Update Draft New Posting master (DraftPostingNo, DraftPostingDate, DraftPostingStatus).</summary>
    [HttpPost]
    public async Task<ResultViewModel> UpdateDraftNewPosting([FromBody] UpdateDraftNewPostingRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>Update TransferRabUnitId and Remarks on DraftPostingDetail rows.</summary>
    [HttpPost]
    public async Task<ResultViewModel> UpdateDraftPostingDetails([FromBody] UpdateDraftPostingDetailsRequest request)
    {
        var result = await _mediator.Send(request);
        Response.StatusCode = result.StatusCode;
        return result;
    }

    /// <summary>Set TransferRabUnitId on a draft detail row by DraftPostingMasterId + EmployeeId (New or Inter).</summary>
    [HttpPost]
    public async Task<ResultViewModel> SetDraftDetailTransferUnit([FromBody] SetDraftDetailTransferUnitRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>Remove employees from a draft posting list and revert to supernumerary.</summary>
    [HttpPost]
    public async Task<ResultViewModel> RemoveDraftPostingDetails([FromBody] RemoveDraftPostingDetailsRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>Remove a single member from a draft (New/Inter) before a note-sheet is generated,
    /// reverting them to the draft-selectable status so they reappear in the Add-Draft top list.</summary>
    [HttpPost]
    public async Task<ResultViewModel> RemoveDraftMember([FromBody] RemoveDraftMemberRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>Get the removal history log for a draft posting list.</summary>
    [HttpGet]
    public async Task<ActionResult<List<rab.Models.PostingMemberRemovalHistory>>> GetPostingMemberRemovalHistory(
        [FromQuery] int draftPostingMasterId,
        [FromQuery] bool isInterPosting = false)
    {
        var list = await _mediator.Send(new Queries.Posting.GetPostingMemberRemovalHistoryRequest(draftPostingMasterId, isInterPosting));
        return Ok(list);
    }

    /// <summary>Get the latest removal history for a list of employee IDs (across all postings).</summary>
    [HttpPost]
    public async Task<ActionResult<List<ViewModels.EmployeeRemovalInfoVm>>> GetRemovalHistoryByEmployeeIds(
        [FromBody] List<int> employeeIds)
    {
        var list = await _mediator.Send(new Queries.Posting.GetRemovalHistoryByEmployeeIdsRequest(employeeIds));
        return Ok(list);
    }

    /// <summary>Get the most recent cancelled inter posting (joining cancelled) per employee — for the note-sheet remarks note.</summary>
    [HttpPost]
    public async Task<ActionResult<List<ViewModels.CancelledInterPostingInfoVm>>> GetLastCancelledInterPostingByEmployeeIds(
        [FromBody] List<int> employeeIds, [FromQuery] string postingType = PostingType.InterPosting)
    {
        var list = await _mediator.Send(new Queries.Posting.GetLastCancelledInterPostingByEmployeeIdsRequest(employeeIds, postingType));
        return Ok(list);
    }

    /// <summary>Full note-sheet processing list for an employee (all types + downstream status).</summary>
    [HttpGet("{employeeId:int}")]
    public async Task<ActionResult<List<ViewModels.EmployeeNoteSheetProcessingDto>>> GetEmployeeNoteSheetProcessingList(int employeeId)
    {
        var list = await _mediator.Send(new Queries.Posting.GetEmployeeNoteSheetProcessingListRequest(employeeId));
        return Ok(list);
    }

    /// <summary>Get employees in a Draft Posting list from vw_DraftPostingWithEmployees view.</summary>
    [HttpGet("{draftPostingMasterId:int}")]
    public async Task<ActionResult<List<VwDraftPostingWithEmployees>>> GetDraftPostingEmployees(int draftPostingMasterId)
    {
        var list = await _mediator.Send(new GetDraftPostingEmployeesRequest(draftPostingMasterId));
        return Ok(list);
    }

    // ── Draft Inter Posting ─────────────────────────────────────────

    /// <summary>Save Draft Inter Posting: creates master + details and sets IsSendingNotesheetStatus to draftInterPosting for selected employees.</summary>
    [HttpPost]
    public async Task<ResultViewModel> SaveDraftInterPosting([FromBody] CreateDraftInterPostingRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>List all Draft Inter Posting masters.</summary>
    [HttpGet]
    public async Task<ActionResult<List<DraftInterPostingMasterDto>>> GetDraftInterPostingMasters()
    {
        var list = await _mediator.Send(new GetDraftInterPostingMastersRequest());
        return Ok(list);
    }

    /// <summary>Get single Draft Inter Posting by id with details (for Edit).</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<DraftInterPostingMasterWithDetailsDto>> GetDraftInterPostingById(int id)
    {
        var draft = await _mediator.Send(new GetDraftInterPostingByIdRequest(id));
        if (draft == null) return NotFound();
        return Ok(draft);
    }

    /// <summary>Update Draft Inter Posting master.</summary>
    [HttpPost]
    public async Task<ResultViewModel> UpdateDraftInterPosting([FromBody] UpdateDraftInterPostingRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>Update TransferRabUnitId and Remarks on DraftInterPostingDetail rows.</summary>
    [HttpPost]
    public async Task<ResultViewModel> UpdateDraftInterPostingDetails([FromBody] UpdateDraftInterPostingDetailsRequest request)
    {
        var result = await _mediator.Send(request);
        Response.StatusCode = result.StatusCode;
        return result;
    }

    /// <summary>Delete an empty Draft Inter Posting (no members, no note-sheet generated).</summary>
    [HttpDelete("{id:int}")]
    public async Task<ResultViewModel> DeleteDraftInterPosting(int id)
    {
        var result = await _mediator.Send(new DeleteDraftInterPostingRequest(id));
        Response.StatusCode = result.StatusCode;
        return result;
    }
    /// <summary>Get employees in a Draft Inter Posting list from vw_DraftInterPostingWithEmployees view.</summary>
    [HttpGet("{draftInterPostingMasterId:int}")]
    public async Task<ActionResult<List<VwDraftInterPostingWithEmployees>>> GetDraftInterPostingEmployees(int draftInterPostingMasterId)
    {
        var list = await _mediator.Send(new GetDraftInterPostingEmployeesRequest(draftInterPostingMasterId));
        return Ok(list);
    }

    // ── Posting Receive ─────────────────────────────────────────────

    /// <summary>Get all posting receive records (grouped by posting order on frontend).</summary>
    [HttpGet]
    public async Task<ActionResult<List<VwPostingReceiveWithEmployees>>> GetApprovedPostingOrders()
    {
        var list = await _mediator.Send(new GetApprovedPostingOrdersRequest());
        return Ok(list);
    }

    /// <summary>Get pending receive members, optionally filtered by DraftPostingMasterId or PostingOrderMasterId.</summary>
    [HttpGet]
    public async Task<ActionResult<List<VwPostingReceiveWithEmployees>>> GetPendingPostingReceive(
        [FromQuery] int? draftPostingMasterId = null,
        [FromQuery] int? postingOrderMasterId = null)
    {
        var list = await _mediator.Send(new GetPendingPostingReceiveRequest(draftPostingMasterId, postingOrderMasterId));
        return Ok(list);
    }

    /// <summary>
    /// Get the "Pending List for Joining — New Posting": employees whose posting order has been
    /// generated but who have not yet joined (ReceiveStatus = 'Pending'). Optional PostingType filter ('New' | 'Inter').
    /// Always scoped to the caller's accessible org-tree closure + member-type allowlist so the
    /// list never shows employees outside their permissions.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<VwPendingPostingJoining>>> GetPendingPostingJoining(
        [FromQuery] string postingType = null,
        [FromQuery] bool onlyCancelled = false,
        [FromQuery] PendingJoiningScopeSide scopeSide = PendingJoiningScopeSide.Both)
    {
        var req = new GetPendingPostingJoiningRequest(postingType)
            with { CurrentUserId = GetCurrentUserId(), OnlyCancelled = onlyCancelled, ScopeSide = scopeSide };
        var list = await _mediator.Send(req);
        return Ok(list);
    }

    /// <summary>
    /// Single-employee lookup of ACTIVE pending-joining rows (approved, not received,
    /// not cancelled) across New AND Inter posting. Used by the Movement form when a
    /// member is added via search: apply the pending-posting handover automatically
    /// (Permanent + destination from the posting) or warn if a movement already exists.
    /// </summary>
    [HttpGet("{employeeId}")]
    public async Task<ActionResult<List<VwPendingPostingJoining>>> GetPendingJoiningByEmployee(int employeeId)
    {
        var list = await _mediator.Send(new GetPendingJoiningByEmployeeRequest(employeeId));
        return Ok(list);
    }

    /// <summary>
    /// Report variant of the pending inter-posting list: same scoped rows, but
    /// each row carries the employee's Additional Remarks (bullet-joined) for the
    /// report's Remarks column. Separate from the operational endpoint above so
    /// that list pays no remarks-enrichment cost.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<VwPendingPostingJoining>>> GetPendingInterPostingReport(
        [FromQuery] string postingType = null)
    {
        var req = new GetPendingInterPostingReportRequest(postingType)
            with { CurrentUserId = GetCurrentUserId() };
        var list = await _mediator.Send(req);
        return Ok(list);
    }

    /// <summary>
    /// Server-side paginated list of cancelled joinings (JoinStatus = Cancel).
    /// Body: { postingType, pagination: { page_no, row_per_page } }.
    /// Returns { datalist, pages: { Rows, TotalPages } }.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<object>> GetCancelledPostingJoiningPaginated(
        [FromBody] GetCancelledPostingJoiningPaginatedRequest request)
    {
        var req = (request ?? new GetCancelledPostingJoiningPaginatedRequest())
            with { CurrentUserId = GetCurrentUserId() };
        var (items, totalCount) = await _mediator.Send(req);
        var pg = req.Pagination ?? new Pagination();
        var size = pg.row_per_page < 1 ? 20 : pg.row_per_page;
        var totalPages = totalCount == 0 ? 0 : (totalCount + size - 1) / size;
        return Ok(new { datalist = items, pages = new { Rows = totalCount, TotalPages = totalPages } });
    }

    private string? GetCurrentUserId()
    {
        return User?.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/userdata")?.Value
            ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? User?.FindFirst("sub")?.Value
            ?? User?.FindFirst("Id")?.Value;
    }

    /// <summary>Get receive history, optionally filtered by DraftPostingMasterId or PostingOrderMasterId.</summary>
    [HttpGet]
    public async Task<ActionResult<List<VwPostingReceiveWithEmployees>>> GetPostingReceiveHistory(
        [FromQuery] int? draftPostingMasterId = null,
        [FromQuery] int? postingOrderMasterId = null)
    {
        var list = await _mediator.Send(new GetPostingReceiveHistoryRequest(draftPostingMasterId, postingOrderMasterId));
        return Ok(list);
    }

    /// <summary>Mark one or more posting members as received with joining date.</summary>
    [HttpPost]
    public async Task<ResultViewModel> ReceivePostingMembers([FromBody] ReceivePostingMembersRequest request)
    {
        var result = await _mediator.Send(request);
        Response.StatusCode = result.StatusCode;
        return result;
    }

    /// <summary>Create PostingReceive records for an approved posting notesheet.</summary>
    [HttpPost]
    public async Task<ResultViewModel> CreatePostingReceiveRecords([FromBody] CreatePostingReceiveRecordsRequest request)
    {
        return await _mediator.Send(request);
    }

    // ── Posting Order ─────────────────────────────────────────────

    /// <summary>Create a new Posting Order from an approved NoteSheet.</summary>
    [HttpPost]
    public async Task<ResultViewModel> CreatePostingOrder([FromBody] CreatePostingOrderRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>Update an existing Posting Order.</summary>
    [HttpPost]
    public async Task<ResultViewModel> UpdatePostingOrder([FromBody] UpdatePostingOrderRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>Add a single employee directly to an existing Posting Order (immediate DB persist).</summary>
    [HttpPost]
    public async Task<ResultViewModel> AddPostingOrderEmployee([FromBody] AddPostingOrderEmployeeRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>Remove a single employee from an existing Posting Order (immediate DB persist + history).</summary>
    [HttpPost]
    public async Task<ResultViewModel> RemovePostingOrderEmployee([FromBody] RemovePostingOrderEmployeeRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>List all Posting Order masters.</summary>
    [HttpGet]
    public async Task<ActionResult<List<PostingOrderMasterDto>>> GetPostingOrderMasters()
    {
        var list = await _mediator.Send(new GetPostingOrderMastersRequest());
        return Ok(list);
    }

    /// <summary>
    /// Get approved NoteSheets of the given type that don't yet have a generated Posting Order.
    /// Used by the posting-order-generate dropdown.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<ApprovedNoteSheetForPostingOrderDto>>> GetApprovedNoteSheetsForPostingOrder([FromQuery] string noteSheetType)
    {
        var list = await _mediator.Send(new GetApprovedNoteSheetsForPostingOrderRequest(noteSheetType));
        return Ok(list);
    }

    /// <summary>
    /// Remaining members (not yet on any posting order) of one or more approved New/Inter
    /// posting notesheets — same row shape as GetDraftPostingEmployees /
    /// GetDraftInterPostingEmployees plus noteSheetId + noteSheetNo. Used by the posting order
    /// generate pages (single notesheet) and the split / merge pages (several).
    /// </summary>
    [HttpGet]
    public async Task<ActionResult> GetRemainingNoteSheetMembers([FromQuery] List<int> noteSheetIds, [FromQuery] string postingType)
    {
        var list = await _mediator.Send(new GetRemainingNoteSheetMembersRequest(noteSheetIds, postingType));
        return Ok(list);
    }

    /// <summary>Get single Posting Order by id with details.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<PostingOrderMasterWithDetailsDto>> GetPostingOrderById(int id)
    {
        var order = await _mediator.Send(new GetPostingOrderByIdRequest(id));
        if (order == null) return NotFound();
        return Ok(order);
    }

    /// <summary>Get posting order employees with full details from vw_NewPostingOrderWithEmployees.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<List<VwNewPostingOrderWithEmployees>>> GetPostingOrderEmployees(int id)
    {
        var list = await _mediator.Send(new GetPostingOrderEmployeesRequest(id));
        return Ok(list);
    }

    /// <summary>Get mapped users (with employee ID) for approval person dropdown.</summary>
    [HttpGet]
    public async Task<ActionResult<List<ApprovalPersonDropdownDto>>> GetApprovalEmployees([FromQuery] string search = null)
    {
        var list = await _mediator.Send(new GetMappedEmployeesForDropdownQuery(search));
        return Ok(list);
    }

    /// <summary>Approve a posting order with an optional note.</summary>
    [HttpPost]
    public async Task<ResultViewModel> ApprovePostingOrder([FromBody] ApprovePostingOrderRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>Cancel a posting order with a reason.</summary>
    [HttpPost]
    public async Task<ResultViewModel> CancelPostingOrder([FromBody] CancelPostingOrderRequest request)
    {
        return await _mediator.Send(request);
    }

    /// <summary>
    /// Cancel a single member's joining on an approved posting order
    /// (sets PostingOrderDetail.JoinStatus = Cancel). Used by the
    /// Pending Posting Joining page in place of removal.
    /// </summary>
    [HttpPost]
    public async Task<ResultViewModel> CancelPostingJoining([FromBody] CancelPostingJoiningRequest request)
    {
        return await _mediator.Send(request);
    }
}
