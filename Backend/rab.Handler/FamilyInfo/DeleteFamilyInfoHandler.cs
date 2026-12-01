using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.FamilyInfo;

namespace Handler.FamilyInfo
{
	public class DeleteFamilyInfoHandler : IRequestHandler<DeleteFamilyInfo, ResultViewModel>
	{
		private readonly IFamilyInfo ifamilyinfo;
		public DeleteFamilyInfoHandler(IFamilyInfo _ifamilyinfo)
		{
			ifamilyinfo = _ifamilyinfo;
		}
		public async Task<ResultViewModel> Handle(DeleteFamilyInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ifamilyinfo.DeleteAsync(x=> x.EmployeeId == request.EmployeeId & x.FMID == request.FMID);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
