using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.EducationInfo;

namespace Handler.EducationInfo
{
	public class UpdateEducationInfoHandler : IRequestHandler<UpdateEducationInfo, ResultViewModel>
	{
		private readonly IEducationInfo ieducationinfo;
		public UpdateEducationInfoHandler(IEducationInfo _ieducationinfo)
		{
			ieducationinfo = _ieducationinfo;
		}
		public async Task<ResultViewModel> Handle(UpdateEducationInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ieducationinfo.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
