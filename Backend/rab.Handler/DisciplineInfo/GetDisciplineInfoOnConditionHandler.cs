using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.DisciplineInfo;

namespace Handler.DisciplineInfo
{
	public class GetDisciplineInfoOnConditionHandler : IRequestHandler<GetDisciplineInfoOnCondition, IQueryable<rab.Models.DisciplineInfo>>
	{
		private readonly IDisciplineInfo idisciplineinfo;
		public GetDisciplineInfoOnConditionHandler(IDisciplineInfo _idisciplineinfo)
		{
			idisciplineinfo = _idisciplineinfo;
		}
		public async Task<IQueryable<rab.Models.DisciplineInfo>> Handle(GetDisciplineInfoOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await idisciplineinfo.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
