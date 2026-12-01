using MediatR;
using System.Linq.Expressions;namespace Queries.RoleMenuPermission
{

	public record GetRoleMenuPermissionOnKeys(Int64 Id): IRequest<IQueryable<rab.Models.RoleMenuPermission>>;

}
