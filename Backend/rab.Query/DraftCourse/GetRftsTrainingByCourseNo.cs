using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Queries.DraftCourse;

public record GetRftsTrainingByCourseNoRequest(string CourseNo) : IRequest<List<RftsTrainingDto>>;
