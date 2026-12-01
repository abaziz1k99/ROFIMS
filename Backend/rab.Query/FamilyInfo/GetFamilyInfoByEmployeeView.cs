using MediatR;
using rab.Models;

namespace Queries.FamilyInfo;

/// <summary>
/// Gets family information list from vw_FamilyInfoByEmployee by EmployeeID.
/// </summary>
public record GetFamilyInfoByEmployeeView(int EmployeeId) : IRequest<List<FamilyInfoByEmployeeView>>;
