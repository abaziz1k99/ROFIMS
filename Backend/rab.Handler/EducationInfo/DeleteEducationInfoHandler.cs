using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.EducationInfo;

namespace Handler.EducationInfo
{
	public class DeleteEducationInfoHandler : IRequestHandler<DeleteEducationInfo, ResultViewModel>
	{
		private readonly IEducationInfo ieducationinfo;
		public DeleteEducationInfoHandler(IEducationInfo _ieducationinfo)
		{
			ieducationinfo = _ieducationinfo;
		}
		public async Task<ResultViewModel> Handle(DeleteEducationInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ieducationinfo.DeleteAsync(x=> x.EmployeeId == request.EmployeeId & x.EducationId == request.EducationId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
