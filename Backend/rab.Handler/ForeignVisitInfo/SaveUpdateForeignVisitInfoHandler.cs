using MediatR;
using Interfaces;
using ViewModels;
using Commands.ForeignVisitInfo;

namespace Handler.ForeignVisitInfo
{
	public class SaveUpdateForeignVisitInfoHandler : IRequestHandler<SaveUpdateForeignVisitInfo, ResultViewModel>
	{
		private readonly IForeignVisitInfo iforeignvisitinfo;
		public SaveUpdateForeignVisitInfoHandler(IForeignVisitInfo _iforeignvisitinfo)
		{
			iforeignvisitinfo = _iforeignvisitinfo;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateForeignVisitInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iforeignvisitinfo.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
