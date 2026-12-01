using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Commands.DraftCourse;
using Interfaces;
using MediatR;
using rab.Models;
using ViewModels;

namespace Handler.DraftCourse;

public class AddMembersToDraftHandler : IRequestHandler<AddMembersToDraftRequest, ResultViewModel>
{
    private readonly IDraftCourseService _service;

    public AddMembersToDraftHandler(IDraftCourseService service) => _service = service;

    public async Task<ResultViewModel> Handle(AddMembersToDraftRequest request, CancellationToken cancellationToken)
    {
        try
        {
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
            await _service.AddMembersToDraftAsync(request.DraftListId, members, cancellationToken);
            return new ResultViewModel { StatusCode = 200, Description = "OK" };
        }
        catch (Exception ex)
        {
            return new ResultViewModel { StatusCode = 500, Description = ex.Message };
        }
    }
}
