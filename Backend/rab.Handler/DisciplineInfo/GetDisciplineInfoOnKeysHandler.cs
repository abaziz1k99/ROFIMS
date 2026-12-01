using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.DisciplineInfo;

namespace Handler.DisciplineInfo
{
	public class GetDisciplineInfoOnKeysHandler : IRequestHandler<GetDisciplineInfoOnKeys, IQueryable<rab.Models.DisciplineInfo>>
	{
		private readonly IDisciplineInfo idisciplineinfo;
		public GetDisciplineInfoOnKeysHandler(IDisciplineInfo _idisciplineinfo)
		{
			idisciplineinfo = _idisciplineinfo;
		}
		public async Task<IQueryable<rab.Models.DisciplineInfo>> Handle(GetDisciplineInfoOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await idisciplineinfo.FindByConditionAsync(x=> x.EmployeeId == request.EmployeeId & x.DisciplineId == request.DisciplineId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
