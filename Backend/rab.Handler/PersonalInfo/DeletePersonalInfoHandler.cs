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
	public class DeletePersonalInfoHandler : IRequestHandler<DeletePersonalInfo, ResultViewModel>
	{
		private readonly IPersonalInfo ipersonalinfo;
		public DeletePersonalInfoHandler(IPersonalInfo _ipersonalinfo)
		{
			ipersonalinfo = _ipersonalinfo;
		}
		public async Task<ResultViewModel> Handle(DeletePersonalInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await ipersonalinfo.DeleteAsync(x=> x.EmployeeID == request.EmployeeID);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
