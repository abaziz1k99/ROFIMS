using MediatR;
using ViewModels;

namespace Queries.RftsCourseRef;

/// <summary>
/// Paged list for the RFTS Course / Reference grid. <paramref name="Search"/>
/// matches on Course No / Reference No.
/// </summary>
public record GetRftsCourseRefsPagedRequest(
    string Search,
    int PageNo,
    int RowPerPage
) : IRequest<PagedRftsCourseRefResult>;
