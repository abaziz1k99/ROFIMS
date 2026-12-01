using MediatR;
using rab.Models;

namespace Queries.EducationInfo;

public record GetEducationInfoByEmployeeView(int EmployeeId) : IRequest<List<EducationInfoByEmployeeView>>;
