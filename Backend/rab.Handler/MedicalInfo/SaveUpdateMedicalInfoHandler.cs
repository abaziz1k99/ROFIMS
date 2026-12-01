using MediatR;
using Interfaces;
using ViewModels;
using Commands.MedicalInfo;

namespace Handler.MedicalInfo
{
	public class SaveUpdateMedicalInfoHandler : IRequestHandler<SaveUpdateMedicalInfo, ResultViewModel>
	{
		private readonly IMedicalInfo imedicalinfo;
		public SaveUpdateMedicalInfoHandler(IMedicalInfo _imedicalinfo)
		{
			imedicalinfo = _imedicalinfo;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateMedicalInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imedicalinfo.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
