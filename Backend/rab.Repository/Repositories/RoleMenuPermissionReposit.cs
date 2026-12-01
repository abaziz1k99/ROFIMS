
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class RoleMenuPermissionReposit: RepositoryBase<RoleMenuPermission>, IRoleMenuPermission
	{
		public RoleMenuPermissionReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
