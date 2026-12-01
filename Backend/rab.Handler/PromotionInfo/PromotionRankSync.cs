using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Handler.PromotionInfo
{
    /// <summary>
    /// Keeps EmployeeInfo.Rank in sync with the employee's most recent PromotionInfo.PromotedRank.
    /// Invoked after an insert / update of a promotion row. The "latest" promotion is picked by
    /// PromotedDate descending, then PromotionID descending as a tiebreaker. Rows whose PromotedRank
    /// is null are ignored so they don't clear a previously-set rank.
    /// </summary>
    internal static class PromotionRankSync
    {
        public static async Task SyncEmployeeRankIfLatestAsync(Entity db, int employeeId, CancellationToken cancellationToken)
        {
            if (employeeId <= 0) return;

            var latestPromotedRank = await db.PromotionInfo
                .Where(p => p.EmployeeID == employeeId && p.PromotedRank != null)
                .OrderByDescending(p => p.PromotedDate)
                .ThenByDescending(p => p.PromotionID)
                .Select(p => p.PromotedRank)
                .FirstOrDefaultAsync(cancellationToken);

            if (latestPromotedRank == null) return;

            var employee = await db.EmployeeInfo.FirstOrDefaultAsync(e => e.EmployeeID == employeeId, cancellationToken);
            if (employee == null) return;

            if (employee.Rank != latestPromotedRank)
            {
                employee.Rank = latestPromotedRank;
                await db.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
