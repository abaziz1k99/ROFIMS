using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Commands.Menu;

namespace Handler.Menu
{
	public class UpdateMenuHandler : IRequestHandler<UpdateMenu, ResultViewModel>
	{
		private readonly IMenu imenu;
		public UpdateMenuHandler(IMenu _imenu)
		{
			imenu = _imenu;
		}
		public async Task<ResultViewModel> Handle(UpdateMenu request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await imenu.UpdateAsync(request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
