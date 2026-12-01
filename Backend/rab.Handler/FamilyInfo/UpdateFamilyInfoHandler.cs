using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.FamilyInfo;

namespace Handler.FamilyInfo
{
	public class UpdateFamilyInfoHandler : IRequestHandler<UpdateFamilyInfo, ResultViewModel>
	{
		private readonly IFamilyInfo ifamilyinfo;
		public UpdateFamilyInfoHandler(IFamilyInfo _ifamilyinfo)
		{
			ifamilyinfo = _ifamilyinfo;
		}
		public async Task<ResultViewModel> Handle(UpdateFamilyInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ifamilyinfo.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
