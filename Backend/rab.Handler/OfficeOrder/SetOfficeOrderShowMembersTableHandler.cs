using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.OfficeOrder;
using Interfaces;
using MediatR;
using ViewModels;

namespace Handler.OfficeOrder;

public class SetOfficeOrderShowMembersTableHandler : IRequestHandler<SetOfficeOrderShowMembersTableRequest, ResultViewModel>
{
    private readonly IOfficeOrderService _service;

    public SetOfficeOrderShowMembersTableHandler(IOfficeOrderService service)
    {
        _service = service;
    }

    public async Task<ResultViewModel> Handle(SetOfficeOrderShowMembersTableRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return await _service.SetShowMembersTableAsync(request.Id, request.ShowMembersTable, request.UpdatedBy, cancellationToken);
        }
        catch (Exception ex)
        {
            return new ResultViewModel { StatusCode = 500, Description = ex.Message };
        }
    }
}
