using  rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.RoleMenuPermission;

namespace Handler.RoleMenuPermission
{
	public class GetAllRoleMenuPermissionHandler : IRequestHandler<GetAllRoleMenuPermission, IQueryable<rab.Models.RoleMenuPermission>>
	{
		private readonly IRoleMenuPermission irepo;
		public GetAllRoleMenuPermissionHandler(IRoleMenuPermission _irepo)
		{
			irepo = _irepo;
		}
		public async Task<IQueryable<rab.Models.RoleMenuPermission>> Handle(GetAllRoleMenuPermission request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irepo.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
