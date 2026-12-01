using  rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.NomineeInfo;

namespace Handler.NomineeInfo
{
	public class GetAllNomineeInfoHandler : IRequestHandler<GetAllNomineeInfo, IQueryable<rab.Models.NomineeInfo>>
	{
		private readonly INomineeInfo inomineeinfo;
		public GetAllNomineeInfoHandler(INomineeInfo _inomineeinfo)
		{
			inomineeinfo = _inomineeinfo;
		}
		public async Task<IQueryable<rab.Models.NomineeInfo>> Handle(GetAllNomineeInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await inomineeinfo.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
