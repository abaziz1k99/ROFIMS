using MediatR;
using Interfaces;
using ViewModels;
using Commands.FamilyInfo;

namespace Handler.FamilyInfo
{
	public class SaveUpdateFamilyInfoHandler : IRequestHandler<SaveUpdateFamilyInfo, ResultViewModel>
	{
		private readonly IFamilyInfo ifamilyinfo;
		public SaveUpdateFamilyInfoHandler(IFamilyInfo _ifamilyinfo)
		{
			ifamilyinfo = _ifamilyinfo;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateFamilyInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ifamilyinfo.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
