using  rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.CommonCode;

namespace Handler.CommonCode
{
	public class GetAllPaginatedCommonCodeHandler : IRequestHandler<GetAllPaginatedCommonCode, List<rab.Models.CommonCode>>
	{
		private readonly ICommonCode icommoncode;
		public GetAllPaginatedCommonCodeHandler(ICommonCode _icommoncode)
		{
			icommoncode = _icommoncode;
		}
		public async Task<List<rab.Models.CommonCode>> Handle(GetAllPaginatedCommonCode request, CancellationToken cancellationToken)
		{
			try
			{
				var data = icommoncode.FindAllPaginated(request.Paginated);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
