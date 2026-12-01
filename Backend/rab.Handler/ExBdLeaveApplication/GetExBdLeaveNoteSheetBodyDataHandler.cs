using Interfaces;
using MediatR;
using Queries.ExBdLeaveApplication;
using rab.Models;

namespace Handler.ExBdLeaveApplication;

public class GetExBdLeaveNoteSheetBodyDataHandler : IRequestHandler<GetExBdLeaveNoteSheetBodyData, ExBdLeaveNoteSheetBodyData>
{
    private readonly IExBdLeaveNoteSheetBodyDataQuery _query;

    public GetExBdLeaveNoteSheetBodyDataHandler(IExBdLeaveNoteSheetBodyDataQuery query)
    {
        _query = query;
    }

    public async Task<ExBdLeaveNoteSheetBodyData> Handle(GetExBdLeaveNoteSheetBodyData request, CancellationToken cancellationToken)
    {
        return await _query.GetByApplicationIdAsync(request.ExBdLeaveApplicationId, cancellationToken);
    }
}
