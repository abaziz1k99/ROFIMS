using rab.Models;
using System;
using MediatR;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.TrainingInstitute;

namespace Handler.TrainingInstitute
{
	public class GetTrainingInstituteOnKeysHandler : IRequestHandler<GetTrainingInstituteOnKeys, IQueryable<rab.Models.TrainingInstitute>>
	{
		private readonly ITrainingInstitute itraininginstitute;
		public GetTrainingInstituteOnKeysHandler(ITrainingInstitute _itraininginstitute)
		{
			itraininginstitute = _itraininginstitute;
		}
		public async Task<IQueryable<rab.Models.TrainingInstitute>> Handle(GetTrainingInstituteOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await itraininginstitute.FindByConditionAsync(x=> x.TrainingInstituteId == request.TrainingInstituteId);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
