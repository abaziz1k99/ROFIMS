using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.EmployeeInfo;

namespace Handler.EmployeeInfo
{
	public class GetEmployeeInfoOnConditionHandler : IRequestHandler<GetEmployeeInfoOnCondition, IQueryable<rab.Models.EmployeeInfo>>
	{
		private readonly IEmployeeInfo iemployeeinfo;
		public GetEmployeeInfoOnConditionHandler(IEmployeeInfo _iemployeeinfo)
		{
			iemployeeinfo = _iemployeeinfo;
		}
		public async Task<IQueryable<rab.Models.EmployeeInfo>> Handle(GetEmployeeInfoOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iemployeeinfo.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
