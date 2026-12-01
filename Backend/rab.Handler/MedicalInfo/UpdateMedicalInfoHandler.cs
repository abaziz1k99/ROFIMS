using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.MedicalInfo;

namespace Handler.MedicalInfo
{
	public class UpdateMedicalInfoHandler : IRequestHandler<UpdateMedicalInfo, ResultViewModel>
	{
		private readonly IMedicalInfo imedicalinfo;
		public UpdateMedicalInfoHandler(IMedicalInfo _imedicalinfo)
		{
			imedicalinfo = _imedicalinfo;
		}
		public async Task<ResultViewModel> Handle(UpdateMedicalInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imedicalinfo.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
