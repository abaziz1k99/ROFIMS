using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Queries.RftsCourseRef;

/// <summary>Active (Status = true) course / reference rows for consumer dropdowns.</summary>
public record GetActiveRftsCourseRefsRequest() : IRequest<List<RftsCourseRefDto>>;
