using MediatR;
using System.Linq.Expressions;namespace Queries.RoleMenuPermission
{

	public record GetRoleMenuPermissionByRoleId(string RoleId): IRequest<IQueryable<rab.Models.RoleMenuPermission>>;

}
