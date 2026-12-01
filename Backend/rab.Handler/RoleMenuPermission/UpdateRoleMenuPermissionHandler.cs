using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.RoleMenuPermission;

namespace Handler.RoleMenuPermission
{
	public class UpdateRoleMenuPermissionHandler : IRequestHandler<UpdateRoleMenuPermission, ResultViewModel>
	{
		private readonly IRoleMenuPermission irepo;
		public UpdateRoleMenuPermissionHandler(IRoleMenuPermission _irepo)
		{
			irepo = _irepo;
		}
		public async Task<ResultViewModel> Handle(UpdateRoleMenuPermission request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irepo.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
