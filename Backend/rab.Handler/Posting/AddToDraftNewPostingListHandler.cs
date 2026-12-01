using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Commands.Posting;
using Interfaces;
using MediatR;
using rab.Models;
using ViewModels;

namespace Handler.Posting;

public class AddToDraftNewPostingListHandler : IRequestHandler<AddToDraftNewPostingListRequest, ResultViewModel>
{
    private readonly IDraftPostingService _service;

    public AddToDraftNewPostingListHandler(IDraftPostingService service)
    {
        _service = service;
    }

    public async Task<ResultViewModel> Handle(AddToDraftNewPostingListRequest request, CancellationToken cancellationToken)
    {
        try
        {
            if (request?.Members == null || request.Members.Count == 0)
                return new ResultViewModel { StatusCode = 400, Description = "At least one member required." };

            var members = request.Members.Select(m => new DraftPostingListMember
            {
                EmployeeId = m.EmployeeId,
                ServiceId = m.ServiceId,
                RabId = m.RabId,
                FullNameEN = m.FullNameEN,
                RankName = m.RankName,
                CorpsName = m.CorpsName,
                TradeName = m.TradeName,
                MotherUnitName = m.MotherUnitName,
                JoiningDate = ParseDate(m.JoiningDate),
                RelieverServiceId = m.RelieverServiceId
            }).ToList();

            var list = await _service.AddToDraftNewPostingListAsync(members, request.CreatedBy ?? "User", cancellationToken);
            return new ResultViewModel { StatusCode = 200, Description = "OK", Data = new { Id = list.Id, ListNo = list.ListNo } };
        }
        catch (Exception ex)
        {
            return new ResultViewModel { StatusCode = 500, Description = ex.Message };
        }
    }

    private static DateOnly? ParseDate(string s)
    {
        if (string.IsNullOrEmpty(s)) return null;
        return DateOnly.TryParse(s, out var d) ? d : null;
    }
}
