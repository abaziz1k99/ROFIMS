using MediatR;
using Interfaces;
using ViewModels;
using Commands.EducationInfo;

namespace Handler.EducationInfo
{
	public class SaveUpdateEducationInfoHandler : IRequestHandler<SaveUpdateEducationInfo, ResultViewModel>
	{
		private readonly IEducationInfo ieducationinfo;
		public SaveUpdateEducationInfoHandler(IEducationInfo _ieducationinfo)
		{
			ieducationinfo = _ieducationinfo;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateEducationInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ieducationinfo.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
