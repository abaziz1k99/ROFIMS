using MediatR;
using Interfaces;
using ViewModels;
using Commands.PermPostingMotherOrg;

namespace Handler.PermPostingMotherOrg
{
	public class SaveUpdatePermPostingMotherOrgHandler : IRequestHandler<SaveUpdatePermPostingMotherOrg, ResultViewModel>
	{
		private readonly IPermPostingMotherOrg ipermpostingmotherorg;
		public SaveUpdatePermPostingMotherOrgHandler(IPermPostingMotherOrg _ipermpostingmotherorg)
		{
			ipermpostingmotherorg = _ipermpostingmotherorg;
		}
		public async Task<ResultViewModel> Handle(SaveUpdatePermPostingMotherOrg request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipermpostingmotherorg.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
