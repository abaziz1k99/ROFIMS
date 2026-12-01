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
	public class GetRoleMenuPermissionOnKeysHandler : IRequestHandler<GetRoleMenuPermissionOnKeys, IQueryable<rab.Models.RoleMenuPermission>>
	{
		private readonly IRoleMenuPermission irepo;
		public GetRoleMenuPermissionOnKeysHandler(IRoleMenuPermission _irepo)
		{
			irepo = _irepo;
		}
		public async Task<IQueryable<rab.Models.RoleMenuPermission>> Handle(GetRoleMenuPermissionOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irepo.FindByConditionAsync(x=> x.Id == request.Id);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
