using  rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.ForeignVisitFamilyInfo;

namespace Handler.ForeignVisitFamilyInfo
{
	public class GetAllForeignVisitFamilyInfoHandler : IRequestHandler<GetAllForeignVisitFamilyInfo, IQueryable<rab.Models.ForeignVisitFamilyInfo>>
	{
		private readonly IForeignVisitFamilyInfo iforeignvisitfamilyinfo;
		public GetAllForeignVisitFamilyInfoHandler(IForeignVisitFamilyInfo _iforeignvisitfamilyinfo)
		{
			iforeignvisitfamilyinfo = _iforeignvisitfamilyinfo;
		}
		public async Task<IQueryable<rab.Models.ForeignVisitFamilyInfo>> Handle(GetAllForeignVisitFamilyInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iforeignvisitfamilyinfo.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
