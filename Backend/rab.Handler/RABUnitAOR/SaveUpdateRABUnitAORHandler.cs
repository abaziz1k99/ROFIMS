using MediatR;
using Interfaces;
using ViewModels;
using Commands.RABUnitAOR;

namespace Handler.RABUnitAOR
{
	public class SaveUpdateRABUnitAORHandler : IRequestHandler<SaveUpdateRABUnitAOR, ResultViewModel>
	{
		private readonly IRABUnitAOR irabunitaor;
		public SaveUpdateRABUnitAORHandler(IRABUnitAOR _irabunitaor)
		{
			irabunitaor = _irabunitaor;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateRABUnitAOR request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabunitaor.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
