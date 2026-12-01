using MediatR;
using Interfaces;
using ViewModels;
using Commands.PersonalInfo;

namespace Handler.PersonalInfo
{
	public class SaveUpdatePersonalInfoHandler : IRequestHandler<SaveUpdatePersonalInfo, ResultViewModel>
	{
		private readonly IPersonalInfo ipersonalinfo;
		public SaveUpdatePersonalInfoHandler(IPersonalInfo _ipersonalinfo)
		{
			ipersonalinfo = _ipersonalinfo;
		}
		public async Task<ResultViewModel> Handle(SaveUpdatePersonalInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipersonalinfo.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
