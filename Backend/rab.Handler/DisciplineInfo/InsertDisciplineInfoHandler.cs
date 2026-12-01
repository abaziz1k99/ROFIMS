using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.DisciplineInfo;

namespace Handler.DisciplineInfo
{
	public class InsertDisciplineInfoHandler : IRequestHandler<InsertDisciplineInfo, ResultViewModel>
	{
		private readonly IDisciplineInfo idisciplineinfo;
		public InsertDisciplineInfoHandler(IDisciplineInfo _idisciplineinfo)
		{
			idisciplineinfo = _idisciplineinfo;
		}
		public async Task<ResultViewModel> Handle(InsertDisciplineInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await idisciplineinfo.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
