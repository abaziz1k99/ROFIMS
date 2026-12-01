using rab.Models;
using System;
using MediatR;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.TrainingInstitute;

namespace Handler.TrainingInstitute
{
	public class GetTrainingInstituteOnConditionHandler : IRequestHandler<GetTrainingInstituteOnCondition, IQueryable<rab.Models.TrainingInstitute>>
	{
		private readonly ITrainingInstitute itraininginstitute;
		public GetTrainingInstituteOnConditionHandler(ITrainingInstitute _itraininginstitute)
		{
			itraininginstitute = _itraininginstitute;
		}
		public async Task<IQueryable<rab.Models.TrainingInstitute>> Handle(GetTrainingInstituteOnCondition request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await itraininginstitute.FindByConditionAsync(request.expression);
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
