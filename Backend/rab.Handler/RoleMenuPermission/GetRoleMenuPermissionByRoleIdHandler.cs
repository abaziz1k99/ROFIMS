using rab.Models;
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
	public class GetRoleMenuPermissionByRoleIdHandler : IRequestHandler<GetRoleMenuPermissionByRoleId, IQueryable<rab.Models.RoleMenuPermission>>
	{
		private readonly IRoleMenuPermission irepo;
		public GetRoleMenuPermissionByRoleIdHandler(IRoleMenuPermission _irepo)
		{
			irepo = _irepo;
		}
		public async Task<IQueryable<rab.Models.RoleMenuPermission>> Handle(GetRoleMenuPermissionByRoleId request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irepo.FindByConditionAsync(x=> x.RoleId == request.RoleId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
