using  rab.Models;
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
	public class GetAllTrainingInstituteHandler : IRequestHandler<GetAllTrainingInstitute, IQueryable<rab.Models.TrainingInstitute>>
	{
		private readonly ITrainingInstitute itraininginstitute;
		public GetAllTrainingInstituteHandler(ITrainingInstitute _itraininginstitute)
		{
			itraininginstitute = _itraininginstitute;
		}
		public async Task<IQueryable<rab.Models.TrainingInstitute>> Handle(GetAllTrainingInstitute request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await itraininginstitute.FindAllAsync();
				return data;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}

}
