using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Commands.DraftCourse;
using Interfaces;
using MediatR;
using rab.Models;
using ViewModels;

namespace Handler.DraftCourse;

public class AddToDraftCourseListHandler : IRequestHandler<AddToDraftCourseListRequest, ResultViewModel>
{
    private readonly IDraftCourseService _service;

    public AddToDraftCourseListHandler(IDraftCourseService service)
    {
        _service = service;
    }

    public async Task<ResultViewModel> Handle(AddToDraftCourseListRequest request, CancellationToken cancellationToken)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request?.CourseNo))
                return new ResultViewModel { StatusCode = 400, Description = "CourseNo is required." };
            if (request?.Members == null || request.Members.Count == 0)
                return new ResultViewModel { StatusCode = 400, Description = "At least one member required." };

            var members = request.Members.Select(m => new DraftCourseListMember
            {
                EmployeeId = m.EmployeeId,
                ServiceId = m.ServiceId,
                RabId = m.RabId,
                FullNameEN = m.FullNameEN,
                RankName = m.RankName,
                CorpsName = m.CorpsName,
                TradeName = m.TradeName,
                MotherUnitName = m.MotherUnitName
            }).ToList();

            DateOnly? dateFrom = ParseDate(request.DateFrom);
            DateOnly? dateTo = ParseDate(request.DateTo);

            var list = await _service.AddToDraftCourseListAsync(
                request.CourseNo.Trim(),
                members,
                request.CourseNameId,
                request.CreatedBy ?? "User",
                dateFrom,
                dateTo,
                cancellationToken);
            return new ResultViewModel { StatusCode = 200, Description = "OK", Data = new { Id = list.Id, ListNo = list.ListNo } };
        }
        catch (Exception ex)
        {
            return new ResultViewModel { StatusCode = 500, Description = ex.Message };
        }
    }

    private static DateOnly? ParseDate(string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return null;
        return DateOnly.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : null;
    }
}
