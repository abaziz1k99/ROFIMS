using  rab.Models;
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
	public class GetAllMenuHandler : IRequestHandler<GetAllMenu, IQueryable<rab.Models.Menu>>
	{
		private readonly IMenu imenu;
		public GetAllMenuHandler(IMenu _imenu)
		{
			imenu = _imenu;
		}
		public async Task<IQueryable<rab.Models.Menu>> Handle(GetAllMenu request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imenu.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
