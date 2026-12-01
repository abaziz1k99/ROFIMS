using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.DisciplineInfo;

namespace Handler.DisciplineInfo
{
	public class UpdateDisciplineInfoHandler : IRequestHandler<UpdateDisciplineInfo, ResultViewModel>
	{
		private readonly IDisciplineInfo idisciplineinfo;
		public UpdateDisciplineInfoHandler(IDisciplineInfo _idisciplineinfo)
		{
			idisciplineinfo = _idisciplineinfo;
		}
		public async Task<ResultViewModel> Handle(UpdateDisciplineInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await idisciplineinfo.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
