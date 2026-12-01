using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Queries.DraftCourse;

public record GetRftsTrainingByEmployeeIdRequest(int EmployeeId) : IRequest<List<RftsTrainingDto>>;
