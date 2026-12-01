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
	public class DeleteForeignVisitFamilyInfoHandler : IRequestHandler<DeleteForeignVisitFamilyInfo, ResultViewModel>
	{
		private readonly IForeignVisitFamilyInfo iforeignvisitfamilyinfo;
		public DeleteForeignVisitFamilyInfoHandler(IForeignVisitFamilyInfo _iforeignvisitfamilyinfo)
		{
			iforeignvisitfamilyinfo = _iforeignvisitfamilyinfo;
		}
		public async Task<ResultViewModel> Handle(DeleteForeignVisitFamilyInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iforeignvisitfamilyinfo.DeleteAsync(x=> x.EmployeeId == request.EmployeeId & x.ForeignVisitFamilyId == request.ForeignVisitFamilyId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
