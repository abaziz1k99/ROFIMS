using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.MedicalInfo;

namespace Handler.MedicalInfo
{
	public class DeleteMedicalInfoHandler : IRequestHandler<DeleteMedicalInfo, ResultViewModel>
	{
		private readonly IMedicalInfo imedicalinfo;
		public DeleteMedicalInfoHandler(IMedicalInfo _imedicalinfo)
		{
			imedicalinfo = _imedicalinfo;
		}
		public async Task<ResultViewModel> Handle(DeleteMedicalInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imedicalinfo.DeleteAsync(x=> x.MedicalInfoId == request.MedicalInfoId & x.EmployeeId == request.EmployeeId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
