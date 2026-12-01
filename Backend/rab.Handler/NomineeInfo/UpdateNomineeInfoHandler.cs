using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.NomineeInfo;

namespace Handler.NomineeInfo
{
	public class UpdateNomineeInfoHandler : IRequestHandler<UpdateNomineeInfo, ResultViewModel>
	{
		private readonly INomineeInfo inomineeinfo;
		public UpdateNomineeInfoHandler(INomineeInfo _inomineeinfo)
		{
			inomineeinfo = _inomineeinfo;
		}
		public async Task<ResultViewModel> Handle(UpdateNomineeInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await inomineeinfo.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
