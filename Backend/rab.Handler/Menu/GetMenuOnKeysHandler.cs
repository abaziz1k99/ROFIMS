using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.Menu;

namespace Handler.Menu
{
	public class GetMenuOnKeysHandler : IRequestHandler<GetMenuOnKeys, IQueryable<rab.Models.Menu>>
	{
		private readonly IMenu imenu;
		public GetMenuOnKeysHandler(IMenu _imenu)
		{
			imenu = _imenu;
		}
		public async Task<IQueryable<rab.Models.Menu>> Handle(GetMenuOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imenu.FindByConditionAsync(x=> x.Id == request.Id);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
