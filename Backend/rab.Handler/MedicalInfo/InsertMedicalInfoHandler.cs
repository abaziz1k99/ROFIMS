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
	public class InsertMedicalInfoHandler : IRequestHandler<InsertMedicalInfo, ResultViewModel>
	{
		private readonly IMedicalInfo imedicalinfo;
		public InsertMedicalInfoHandler(IMedicalInfo _imedicalinfo)
		{
			imedicalinfo = _imedicalinfo;
		}
		public async Task<ResultViewModel> Handle(InsertMedicalInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imedicalinfo.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
