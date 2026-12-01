using MediatR;
using Interfaces;
using ViewModels;
using Commands.ForeignVisitFamilyInfo;

namespace Handler.ForeignVisitFamilyInfo
{
	public class SaveUpdateForeignVisitFamilyInfoHandler : IRequestHandler<SaveUpdateForeignVisitFamilyInfo, ResultViewModel>
	{
		private readonly IForeignVisitFamilyInfo iforeignvisitfamilyinfo;
		public SaveUpdateForeignVisitFamilyInfoHandler(IForeignVisitFamilyInfo _iforeignvisitfamilyinfo)
		{
			iforeignvisitfamilyinfo = _iforeignvisitfamilyinfo;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateForeignVisitFamilyInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iforeignvisitfamilyinfo.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
