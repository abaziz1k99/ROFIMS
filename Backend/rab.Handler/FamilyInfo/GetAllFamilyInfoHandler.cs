using  rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.FamilyInfo;

namespace Handler.FamilyInfo
{
	public class GetAllFamilyInfoHandler : IRequestHandler<GetAllFamilyInfo, IQueryable<rab.Models.FamilyInfo>>
	{
		private readonly IFamilyInfo ifamilyinfo;
		public GetAllFamilyInfoHandler(IFamilyInfo _ifamilyinfo)
		{
			ifamilyinfo = _ifamilyinfo;
		}
		public async Task<IQueryable<rab.Models.FamilyInfo>> Handle(GetAllFamilyInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ifamilyinfo.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
