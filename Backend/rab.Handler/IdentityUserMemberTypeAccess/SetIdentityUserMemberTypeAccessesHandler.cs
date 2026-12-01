using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Commands.IdentityUserMemberTypeAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Handler.IdentityUserMemberTypeAccess
{
    public class SetIdentityUserMemberTypeAccessesHandler : IRequestHandler<SetIdentityUserMemberTypeAccesses, ResultViewModel>
    {
        private readonly Entity _db;

        public SetIdentityUserMemberTypeAccessesHandler(Entity db)
        {
            _db = db;
        }

        public async Task<ResultViewModel> Handle(SetIdentityUserMemberTypeAccesses request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.IdentityUserId))
                return new ResultViewModel { StatusCode = 400, Description = "UserId is required." };

            var incoming = (request.MemberTypeIds ?? Array.Empty<int>())
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            // NOTE: No explicit BeginTransactionAsync. A single SaveChangesAsync already wraps the
            // RemoveRange + Adds (and the audit-log row written by the Audit.NET interceptor) in one
            // implicit transaction, so atomicity is preserved. An explicit transaction conflicts with
            // the interceptor's audit write (saved on the same context) and throws
            // "A second operation was started on this context instance".
            try
            {
                var existing = await _db.IdentityUserMemberTypeAccess
                    .Where(a => a.IdentityUserId == request.IdentityUserId)
                    .ToListAsync(cancellationToken);

                if (existing.Count > 0)
                    _db.IdentityUserMemberTypeAccess.RemoveRange(existing);

                var now = DateTimeOffset.UtcNow;
                foreach (var memberTypeId in incoming)
                {
                    _db.IdentityUserMemberTypeAccess.Add(new rab.Models.IdentityUserMemberTypeAccess
                    {
                        IdentityUserId = request.IdentityUserId,
                        MemberTypeId = memberTypeId,
                        InsertBy = request.InsertBy,
                        UpdateBy = request.UpdateBy,
                        DateAdded = now,
                        DateUpdate = now
                    });
                }

                await _db.SaveChangesAsync(cancellationToken);

                return new ResultViewModel
                {
                    StatusCode = 200,
                    Description = incoming.Count == 0
                        ? "Member-type access cleared."
                        : $"Saved {incoming.Count} member-type access entry(ies)."
                };
            }
            catch (Exception ex)
            {
                return new ResultViewModel { StatusCode = 500, Description = ex.Message };
            }
        }
    }
}
