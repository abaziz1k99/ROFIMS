using MediatR;
using ViewModels;

namespace Queries.DraftCourse;

/// <summary>
/// Data for the draft-list nominal roll export. Same shape and grouping as the
/// RFTS Course / Reference roll — CourseRefNo carries the draft's ListNo and
/// CourseDate its ListDate — so both share one renderer on the client.
/// Null when the draft does not exist.
/// </summary>
public record GetDraftCourseNominalRollRequest(int DraftListId) : IRequest<RftsCourseRefReportDto>;
