using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.CommonCode;

namespace Handler.CommonCode
{
	public class GetPaginatedCommonCodeOnConditionHandler : IRequestHandler<GetPaginatedCommonCodeOnCondition, List<rab.Models.CommonCode>>
	{
		private readonly ICommonCode icommoncode;
		public GetPaginatedCommonCodeOnConditionHandler(ICommonCode _icommoncode)
		{
			icommoncode = _icommoncode;
		}
		public Task<List<rab.Models.CommonCode>> Handle(GetPaginatedCommonCodeOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data =  icommoncode.FindByConditionPaginated(request.expression,request.paginated);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
