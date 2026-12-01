using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.NomineeInfo;

namespace Handler.NomineeInfo
{
	public class InsertNomineeInfoHandler : IRequestHandler<InsertNomineeInfo, ResultViewModel>
	{
		private readonly INomineeInfo inomineeinfo;
		public InsertNomineeInfoHandler(INomineeInfo _inomineeinfo)
		{
			inomineeinfo = _inomineeinfo;
		}
		public async Task<ResultViewModel> Handle(InsertNomineeInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await inomineeinfo.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
