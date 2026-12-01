using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.EmployeeInfo;

namespace Handler.EmployeeInfo
{
	public class GetEmployeeInfoOnKeysHandler : IRequestHandler<GetEmployeeInfoOnKeys, IQueryable<rab.Models.EmployeeInfo>>
	{
		private readonly IEmployeeInfo iemployeeinfo;
		public GetEmployeeInfoOnKeysHandler(IEmployeeInfo _iemployeeinfo)
		{
			iemployeeinfo = _iemployeeinfo;
		}
		public async Task<IQueryable<rab.Models.EmployeeInfo>> Handle(GetEmployeeInfoOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iemployeeinfo.FindByConditionAsync(x=> x.EmployeeID == request.EmployeeID);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
