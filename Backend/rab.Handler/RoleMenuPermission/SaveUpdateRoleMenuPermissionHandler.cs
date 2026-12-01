using MediatR;
using Interfaces;
using ViewModels;
using Commands.RoleMenuPermission;

namespace Handler.RoleMenuPermission
{
	public class SaveUpdateRoleMenuPermissionHandler : IRequestHandler<SaveUpdateRoleMenuPermission, ResultViewModel>
	{
		private readonly IRoleMenuPermission irepo;
		public SaveUpdateRoleMenuPermissionHandler(IRoleMenuPermission _irepo)
		{
			irepo = _irepo;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateRoleMenuPermission request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irepo.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
