using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Commands.DraftCourse;
using Interfaces;
using MediatR;

namespace Handler.DraftCourse;

public class SendFromDraftToCourseHandler : IRequestHandler<SendFromDraftToCourseRequest, SendFromDraftToCourseResponse>
{
    private readonly IDraftCourseService _service;

    public SendFromDraftToCourseHandler(IDraftCourseService service)
    {
        _service = service;
    }

    public async Task<SendFromDraftToCourseResponse> Handle(SendFromDraftToCourseRequest request, CancellationToken cancellationToken)
    {
        try
        {
            DateOnly? dateFrom = ParseDate(request.DateFrom);
            DateOnly? dateTo = ParseDate(request.DateTo);
            Dictionary<int, string> memberRemarks = request.MemberRemarks?
                .Where(mr => !string.IsNullOrWhiteSpace(mr.Remarks))
                .ToDictionary(mr => mr.EmployeeId, mr => mr.Remarks.Trim());
            var created = await _service.SendFromDraftToCourseAsync(
                request.DraftListId,
                request.CreatedBy ?? "User",
                request.CourseNo,
                request.CourseType,
                request.CourseName,
                request.TrainingInstituteId,
                dateFrom,
                dateTo,
                request.Result,
                request.Auth,
                request.Remarks,
                memberRemarks,
                cancellationToken);
            return new SendFromDraftToCourseResponse
            {
                StatusCode = 200,
                Description = $"{created} employee(s) sent to course.",
                RecordsCreated = created
            };
        }
        catch (Exception ex)
        {
            return new SendFromDraftToCourseResponse
            {
                StatusCode = 500,
                Description = ex.Message,
                RecordsCreated = 0
            };
        }
    }

    private static DateOnly? ParseDate(string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return null;
        return DateOnly.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : null;
    }
}
