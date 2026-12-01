using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Interfaces;
using ViewModels;
using Commands.NomineeInfo;

namespace Handler.NomineeInfo
{
	public class SaveUpdateNomineeInfoHandler : IRequestHandler<SaveUpdateNomineeInfo, ResultViewModel>
	{
		private readonly INomineeInfo inomineeinfo;
		public SaveUpdateNomineeInfoHandler(INomineeInfo _inomineeinfo)
		{
			inomineeinfo = _inomineeinfo;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateNomineeInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await inomineeinfo.SaveUpdateAsync(request.expression, request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
