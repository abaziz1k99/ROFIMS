using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.RoleMenuPermission;

namespace Handler.RoleMenuPermission
{
	public class DeleteRoleMenuPermissionHandler : IRequestHandler<DeleteRoleMenuPermission, ResultViewModel>
	{
		private readonly IRoleMenuPermission irepo;
		public DeleteRoleMenuPermissionHandler(IRoleMenuPermission _irepo)
		{
			irepo = _irepo;
		}
		public async Task<ResultViewModel> Handle(DeleteRoleMenuPermission request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irepo.DeleteAsync(x=> x.Id == request.Id);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
