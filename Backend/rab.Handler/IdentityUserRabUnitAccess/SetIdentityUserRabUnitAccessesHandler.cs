using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Commands.IdentityUserRabUnitAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Handler.IdentityUserRabUnitAccess
{
    public class SetIdentityUserRabUnitAccessesHandler : IRequestHandler<SetIdentityUserRabUnitAccesses, ResultViewModel>
    {
        private readonly Entity _db;

        public SetIdentityUserRabUnitAccessesHandler(Entity db)
        {
            _db = db;
        }

        public async Task<ResultViewModel> Handle(SetIdentityUserRabUnitAccesses request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.IdentityUserId))
                return new ResultViewModel { StatusCode = 400, Description = "UserId is required." };

            var incoming = (request.RabUnitIds ?? Array.Empty<int>())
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
                var existing = await _db.IdentityUserRabUnitAccess
                    .Where(a => a.IdentityUserId == request.IdentityUserId)
                    .ToListAsync(cancellationToken);

                if (existing.Count > 0)
                    _db.IdentityUserRabUnitAccess.RemoveRange(existing);

                var now = DateTimeOffset.UtcNow;
                foreach (var rabUnitId in incoming)
                {
                    _db.IdentityUserRabUnitAccess.Add(new rab.Models.IdentityUserRabUnitAccess
                    {
                        IdentityUserId = request.IdentityUserId,
                        RabUnitId = rabUnitId,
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
                        ? "RAB Unit access cleared."
                        : $"Saved {incoming.Count} RAB Unit access entry(ies)."
                };
            }
            catch (Exception ex)
            {
                return new ResultViewModel { StatusCode = 500, Description = ex.Message };
            }
        }
    }
}
