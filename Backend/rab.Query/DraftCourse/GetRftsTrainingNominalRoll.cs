using MediatR;
using ViewModels;

namespace Queries.DraftCourse;

/// <summary>
/// Data for the completed-RFTS nominal roll export, keyed by CourseNo — the
/// grouping /emp-rfts-completed browses by. Same shape as the other rolls, so
/// all three share one renderer on the client. Null when the course has no rows.
/// </summary>
public record GetRftsTrainingNominalRollRequest(string CourseNo) : IRequest<RftsCourseRefReportDto>;
