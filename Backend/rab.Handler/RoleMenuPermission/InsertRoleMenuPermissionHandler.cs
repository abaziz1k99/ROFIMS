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
	public class InsertRoleMenuPermissionHandler : IRequestHandler<InsertRoleMenuPermission, ResultViewModel>
	{
		private readonly IRoleMenuPermission irepo;
		public InsertRoleMenuPermissionHandler(IRoleMenuPermission _irepo)
		{
			irepo = _irepo;
		}
		public async Task<ResultViewModel> Handle(InsertRoleMenuPermission request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irepo.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
