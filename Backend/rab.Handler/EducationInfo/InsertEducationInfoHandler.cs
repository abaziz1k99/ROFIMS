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
	public class InsertEducationInfoHandler : IRequestHandler<InsertEducationInfo, ResultViewModel>
	{
		private readonly IEducationInfo ieducationinfo;
		public InsertEducationInfoHandler(IEducationInfo _ieducationinfo)
		{
			ieducationinfo = _ieducationinfo;
		}
		public async Task<ResultViewModel> Handle(InsertEducationInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ieducationinfo.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
