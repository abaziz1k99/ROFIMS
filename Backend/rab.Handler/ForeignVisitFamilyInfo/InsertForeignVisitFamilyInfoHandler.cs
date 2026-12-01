using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.ForeignVisitFamilyInfo;

namespace Handler.ForeignVisitFamilyInfo
{
	public class InsertForeignVisitFamilyInfoHandler : IRequestHandler<InsertForeignVisitFamilyInfo, ResultViewModel>
	{
		private readonly IForeignVisitFamilyInfo iforeignvisitfamilyinfo;
		public InsertForeignVisitFamilyInfoHandler(IForeignVisitFamilyInfo _iforeignvisitfamilyinfo)
		{
			iforeignvisitfamilyinfo = _iforeignvisitfamilyinfo;
		}
		public async Task<ResultViewModel> Handle(InsertForeignVisitFamilyInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iforeignvisitfamilyinfo.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
