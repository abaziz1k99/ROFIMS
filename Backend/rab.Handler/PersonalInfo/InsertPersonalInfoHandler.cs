using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.PersonalInfo;

namespace Handler.PersonalInfo
{
	public class InsertPersonalInfoHandler : IRequestHandler<InsertPersonalInfo, ResultViewModel>
	{
		private readonly IPersonalInfo ipersonalinfo;
		public InsertPersonalInfoHandler(IPersonalInfo _ipersonalinfo)
		{
			ipersonalinfo = _ipersonalinfo;
		}
		public async Task<ResultViewModel> Handle(InsertPersonalInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipersonalinfo.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
