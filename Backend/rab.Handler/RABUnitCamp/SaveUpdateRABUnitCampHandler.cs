using MediatR;
using Interfaces;
using ViewModels;
using Commands.RABUnitCamp;

namespace Handler.RABUnitCamp
{
	public class SaveUpdateRABUnitCampHandler : IRequestHandler<SaveUpdateRABUnitCamp, ResultViewModel>
	{
		private readonly IRABUnitCamp irabunitcamp;
		public SaveUpdateRABUnitCampHandler(IRABUnitCamp _irabunitcamp)
		{
			irabunitcamp = _irabunitcamp;
		}
		public async Task<ResultViewModel> Handle(SaveUpdateRABUnitCamp request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await irabunitcamp.SaveUpdateAsync(request.expression,request.Model);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
