using  rab.Models;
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
	public class GetAllDisciplineInfoHandler : IRequestHandler<GetAllDisciplineInfo, IQueryable<rab.Models.DisciplineInfo>>
	{
		private readonly IDisciplineInfo idisciplineinfo;
		public GetAllDisciplineInfoHandler(IDisciplineInfo _idisciplineinfo)
		{
			idisciplineinfo = _idisciplineinfo;
		}
		public async Task<IQueryable<rab.Models.DisciplineInfo>> Handle(GetAllDisciplineInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await idisciplineinfo.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
