using MediatR;
using Interfaces;
using ViewModels;
using Commands.LeaveInfo;

namespace Handler.LeaveInfo
{
	public class SaveUpdateLeaveInfoHandler : IRequestHandler<SaveUpdateLeaveInfo, ResultViewModel>
	{
		private readonly ILeaveInfo ileaveinfo;
		public SaveUpdateLeaveInfoHandler(ILeaveInfo _ileaveinfo)
		{
			ileaveinfo = _ileaveinfo;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateLeaveInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ileaveinfo.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
