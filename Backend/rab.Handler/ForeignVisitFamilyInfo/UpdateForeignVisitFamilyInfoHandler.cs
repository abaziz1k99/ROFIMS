using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.ForeignVisitFamilyInfo;

namespace Handler.ForeignVisitFamilyInfo
{
	public class UpdateForeignVisitFamilyInfoHandler : IRequestHandler<UpdateForeignVisitFamilyInfo, ResultViewModel>
	{
		private readonly IForeignVisitFamilyInfo iforeignvisitfamilyinfo;
		public UpdateForeignVisitFamilyInfoHandler(IForeignVisitFamilyInfo _iforeignvisitfamilyinfo)
		{
			iforeignvisitfamilyinfo = _iforeignvisitfamilyinfo;
		}
		public async Task<ResultViewModel> Handle(UpdateForeignVisitFamilyInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iforeignvisitfamilyinfo.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
