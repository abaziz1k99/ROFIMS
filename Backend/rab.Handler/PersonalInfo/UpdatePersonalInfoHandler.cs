using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.PersonalInfo;

namespace Handler.PersonalInfo
{
	public class UpdatePersonalInfoHandler : IRequestHandler<UpdatePersonalInfo, ResultViewModel>
	{
		private readonly IPersonalInfo ipersonalinfo;
		public UpdatePersonalInfoHandler(IPersonalInfo _ipersonalinfo)
		{
			ipersonalinfo = _ipersonalinfo;
		}
		public async Task<ResultViewModel> Handle(UpdatePersonalInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipersonalinfo.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
