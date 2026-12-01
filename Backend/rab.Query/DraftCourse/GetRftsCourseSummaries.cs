using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Queries.DraftCourse;

public record GetRftsCourseSummariesRequest : IRequest<List<RftsCourseSummaryDto>>;
