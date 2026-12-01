using MediatR;
using rab.Models;

namespace Queries.CourseInfo;

public record GetCourseInfoByEmployeeView(int EmployeeId) : IRequest<List<CourseInfoByEmployeeView>>;
