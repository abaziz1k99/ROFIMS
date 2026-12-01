using MediatR;
using Interfaces;
using ViewModels;
using Commands.RABUnitLocation;

namespace Handler.RABUnitLocation
{
	public class SaveUpdateRABUnitLocationHandler : IRequestHandler<SaveUpdateRABUnitLocation, ResultViewModel>
	{
		private readonly IRABUnitLocation irabunitlocation;
		public SaveUpdateRABUnitLocationHandler(IRABUnitLocation _irabunitlocation)
		{
			irabunitlocation = _irabunitlocation;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateRABUnitLocation request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabunitlocation.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
