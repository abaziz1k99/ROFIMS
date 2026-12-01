using Commands.DraftCourse;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Queries.DraftCourse;

namespace Controllers;

[Authorize(AuthenticationSchemes = "Bearer")]
[Route("rab/api/[controller]/[action]")]
[ApiController]
    public class DraftCourseController : ControllerBase
{
    private readonly IMediator _mediator;

    public DraftCourseController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ViewModels.ResultViewModel> AddToDraftCourseList([FromBody] AddToDraftCourseListRequest request)
    {
        return await _mediator.Send(request);
    }

    [HttpGet]
    public async Task<System.Collections.Generic.List<ViewModels.DraftCourseListDto>> GetDraftCourseLists()
    {
        return await _mediator.Send(new GetDraftCourseListsRequest());
    }

    [HttpGet("{id:int}")]
    public async Task<ViewModels.DraftCourseListDto> GetDraftCourseListById(int id)
    {
        return await _mediator.Send(new GetDraftCourseListByIdRequest(id));
    }

    /// <summary>Rows for the draft-list nominal roll export (Print / Word / Excel).</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetNominalRoll(int id)
    {
        var dto = await _mediator.Send(new Queries.DraftCourse.GetDraftCourseNominalRollRequest(id));
        if (dto == null) return NotFound();
        return Ok(dto);
    }

    [HttpGet]
    public async Task<System.Collections.Generic.List<ViewModels.DraftCourseListDto>> GetPendingApprovalLists()
    {
        return await _mediator.Send(new GetPendingApprovalListsRequest());
    }

    /// <summary>First approval — moves a Draft list to "Pending for Final Approval".</summary>
    [HttpPost]
    public async Task<ViewModels.ResultViewModel> MoveDraftToPending([FromBody] MoveDraftToPendingRequest request)
    {
        return await _mediator.Send(request);
    }

    [HttpPost]
    public async Task<SendFromDraftToCourseResponse> SendFromDraftToCourse([FromBody] SendFromDraftToCourseRequest request)
    {
        return await _mediator.Send(request);
    }

    [HttpPost]
    public async Task<ViewModels.ResultViewModel> RemoveMembersFromDraft([FromBody] RemoveMembersFromDraftRequest request)
    {
        return await _mediator.Send(request);
    }

    [HttpPost]
    public async Task<ViewModels.ResultViewModel> AddMembersToDraft([FromBody] AddMembersToDraftRequest request)
    {
        return await _mediator.Send(request);
    }

    [HttpPost]
    public async Task<ViewModels.ResultViewModel> DeleteDraft([FromBody] DeleteDraftRequest request)
    {
        return await _mediator.Send(request);
    }

    [HttpGet]
    public async Task<System.Collections.Generic.List<ViewModels.RftsTrainingDto>> GetAllRftsTraining()
    {
        return await _mediator.Send(new Queries.DraftCourse.GetAllRftsTrainingRequest());
    }

    [HttpGet("{employeeId:int}")]
    public async Task<System.Collections.Generic.List<ViewModels.RftsTrainingDto>> GetRftsTrainingByEmployeeId(int employeeId)
    {
        return await _mediator.Send(new Queries.DraftCourse.GetRftsTrainingByEmployeeIdRequest(employeeId));
    }

    /// <summary>Course-group headers for /emp-rfts-completed (one row per CourseNo, count only).</summary>
    [HttpGet]
    public async Task<System.Collections.Generic.List<ViewModels.RftsCourseSummaryDto>> GetRftsCourseSummaries()
    {
        return await _mediator.Send(new Queries.DraftCourse.GetRftsCourseSummariesRequest());
    }

    /// <summary>Members of one RFTS course group, loaded lazily when a course is clicked.</summary>
    [HttpGet]
    public async Task<System.Collections.Generic.List<ViewModels.RftsTrainingDto>> GetRftsTrainingByCourseNo([FromQuery] string courseNo)
    {
        return await _mediator.Send(new Queries.DraftCourse.GetRftsTrainingByCourseNoRequest(courseNo));
    }

    /// <summary>Rows for a completed course's nominal roll export (Print / Word / Excel).</summary>
    [HttpGet]
    public async Task<IActionResult> GetRftsTrainingNominalRoll([FromQuery] string courseNo)
    {
        var dto = await _mediator.Send(new Queries.DraftCourse.GetRftsTrainingNominalRollRequest(courseNo));
        if (dto == null) return NotFound();
        return Ok(dto);
    }
}
