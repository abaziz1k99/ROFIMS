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
	public class DeleteDisciplineInfoHandler : IRequestHandler<DeleteDisciplineInfo, ResultViewModel>
	{
		private readonly IDisciplineInfo idisciplineinfo;
		public DeleteDisciplineInfoHandler(IDisciplineInfo _idisciplineinfo)
		{
			idisciplineinfo = _idisciplineinfo;
		}
		public async Task<ResultViewModel> Handle(DeleteDisciplineInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await idisciplineinfo.DeleteAsync(x=> x.EmployeeId == request.EmployeeId & x.DisciplineId == request.DisciplineId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
