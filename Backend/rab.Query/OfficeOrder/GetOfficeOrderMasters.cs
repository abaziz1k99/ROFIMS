using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Queries.OfficeOrder;

public record GetOfficeOrderMastersRequest : IRequest<List<GeneralNotesheetOfficeOrderDto>>
{
    /// <summary>JWT user id — used to scope the list to the user's accessible member types.</summary>
    public string CurrentUserId { get; init; }
}
