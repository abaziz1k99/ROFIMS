using  rab.Models;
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
	public class GetAllEmployeeInfoHandler : IRequestHandler<GetAllEmployeeInfo, IQueryable<rab.Models.EmployeeInfo>>
	{
		private readonly IEmployeeInfo iemployeeinfo;
		public GetAllEmployeeInfoHandler(IEmployeeInfo _iemployeeinfo)
		{
			iemployeeinfo = _iemployeeinfo;
		}
		public async Task<IQueryable<rab.Models.EmployeeInfo>> Handle(GetAllEmployeeInfo request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await iemployeeinfo.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
