using MediatR;
using ViewModels;

namespace Commands.EmployeeInfo
{
    public record UploadSignature(int EmployeeId, byte[] Signature) : IRequest<ResultViewModel>;
}
