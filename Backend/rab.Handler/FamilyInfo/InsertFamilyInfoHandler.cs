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
	public class InsertFamilyInfoHandler : IRequestHandler<InsertFamilyInfo, ResultViewModel>
	{
		private readonly IFamilyInfo ifamilyinfo;
		public InsertFamilyInfoHandler(IFamilyInfo _ifamilyinfo)
		{
			ifamilyinfo = _ifamilyinfo;
		}
		public async Task<ResultViewModel> Handle(InsertFamilyInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ifamilyinfo.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
