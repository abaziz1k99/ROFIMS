using MediatR;
using ViewModels;

namespace Queries.RftsCourseRef;

/// <summary>Single course / reference row by Id (null when missing or deleted).</summary>
public record GetRftsCourseRefByIdRequest(int Id) : IRequest<RftsCourseRefDto>;
