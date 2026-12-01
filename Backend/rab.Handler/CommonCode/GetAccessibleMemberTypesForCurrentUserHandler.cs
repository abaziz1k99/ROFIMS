using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.CommonCode;

namespace Handler.CommonCode
{
    public class GetAccessibleMemberTypesForCurrentUserHandler
        : IRequestHandler<GetAccessibleMemberTypesForCurrentUser, List<rab.Models.CommonCode>>
    {
        private const string EmployeeTypeCodeType = "EmployeeType";

        private readonly ICommonCode _commonCode;
        private readonly IIdentityUserMemberTypeAccessQuery _accessQuery;

        public GetAccessibleMemberTypesForCurrentUserHandler(
            ICommonCode commonCode,
            IIdentityUserMemberTypeAccessQuery accessQuery)
        {
            _commonCode = commonCode;
            _accessQuery = accessQuery;
        }

        public async Task<List<rab.Models.CommonCode>> Handle(
            GetAccessibleMemberTypesForCurrentUser request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.UserId))
                return new List<rab.Models.CommonCode>();

            var allowedIds = await _accessQuery.GetMemberTypeIdsByUserIdAsync(request.UserId);
            if (allowedIds == null || allowedIds.Count == 0)
                return new List<rab.Models.CommonCode>();

            var query = await _commonCode.FindByConditionAsync(
                c => c.CodeType == EmployeeTypeCodeType
                     && c.Status == true
                     && allowedIds.Contains(c.CodeId));

            return query.ToList();
        }
    }
}
