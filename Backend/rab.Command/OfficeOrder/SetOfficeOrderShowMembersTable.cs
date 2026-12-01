using MediatR;
using ViewModels;

namespace Commands.OfficeOrder;

public record SetOfficeOrderShowMembersTableRequest(
    int Id,
    bool ShowMembersTable,
    string UpdatedBy
) : IRequest<ResultViewModel>;
