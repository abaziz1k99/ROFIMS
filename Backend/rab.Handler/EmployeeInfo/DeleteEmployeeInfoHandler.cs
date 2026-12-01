using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.EmployeeInfo;

namespace Handler.EmployeeInfo
{
	public class DeleteEmployeeInfoHandler : IRequestHandler<DeleteEmployeeInfo, ResultViewModel>
	{
		private readonly IEmployeeInfo iemployeeinfo;
		public DeleteEmployeeInfoHandler(IEmployeeInfo _iemployeeinfo)
		{
			iemployeeinfo = _iemployeeinfo;
		}
		public async Task<ResultViewModel> Handle(DeleteEmployeeInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iemployeeinfo.DeleteAsync(x=> x.EmployeeID == request.EmployeeID);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
