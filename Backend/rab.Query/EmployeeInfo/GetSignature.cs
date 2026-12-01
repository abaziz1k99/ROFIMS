using MediatR;

namespace Queries.EmployeeInfo
{
    public record GetSignature(int EmployeeId) : IRequest<byte[]>;
}
