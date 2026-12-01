using MediatR;
using Interfaces;
using ViewModels;
using Commands.MotherOrg;

namespace Handler.MotherOrg
{
	public class SaveUpdateMotherOrgHandler : IRequestHandler<SaveUpdateMotherOrg, ResultViewModel>
	{
		private readonly IMotherOrg imotherorg;
		public SaveUpdateMotherOrgHandler(IMotherOrg _imotherorg)
		{
			imotherorg = _imotherorg;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateMotherOrg request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imotherorg.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
