using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.Menu;

namespace Handler.Menu
{
	public class InsertMenuHandler : IRequestHandler<InsertMenu, ResultViewModel>
	{
		private readonly IMenu imenu;
		public InsertMenuHandler(IMenu _imenu)
		{
			imenu = _imenu;
		}
		public async Task<ResultViewModel> Handle(InsertMenu request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imenu.SaveAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
