using MediatR;
using ViewModels;

namespace Queries.EmployeeInfo;

/// <summary>
/// Rollup serving member counts per org CommonCode node (for organogram tree).
/// </summary>
public record GetServingOrganogramCounts : IRequest<List<OrganogramCountItem>>;
