using MediatR;
using Interfaces;
using ViewModels;
using Commands.AdditionalRemarksInfo;

namespace Handler.AdditionalRemarksInfo
{
	public class SaveUpdateAdditionalRemarksInfoHandler : IRequestHandler<SaveUpdateAdditionalRemarksInfo, ResultViewModel>
	{
		private readonly IAdditionalRemarksInfo iadditionalremarksinfo;
		public SaveUpdateAdditionalRemarksInfoHandler(IAdditionalRemarksInfo _iadditionalremarksinfo)
		{
			iadditionalremarksinfo = _iadditionalremarksinfo;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateAdditionalRemarksInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iadditionalremarksinfo.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
