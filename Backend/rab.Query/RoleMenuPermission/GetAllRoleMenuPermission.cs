using MediatR;
using System.Linq.Expressions;namespace Queries.RoleMenuPermission
{

	public record GetAllRoleMenuPermission(): IRequest<IQueryable<rab.Models.RoleMenuPermission>>;

}
