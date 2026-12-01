using System.Collections.Generic;
using System.Linq;
using Commands.RftsCourseRef;
using rab.Models;

namespace Handler.RftsCourseRef;

/// <summary>
/// Shared request → entity mapping for course members, used by both the create
/// and update handlers so the de-duplication rule lives in one place.
/// </summary>
internal static class MemberMapper
{
    public static List<RftsCourseRefMember> Map(int courseRefId, List<RftsCourseRefMemberRequest> requests)
    {
        if (requests == null || requests.Count == 0)
            return new List<RftsCourseRefMember>();

        return requests
            .Where(m => m != null && m.EmployeeId > 0)
            // The same employee must not land on one course twice, however the
            // client built its selection.
            .GroupBy(m => m.EmployeeId)
            .Select(g => g.First())
            .Select(m => new RftsCourseRefMember
            {
                RftsCourseRefId = courseRefId,
                EmployeeId = m.EmployeeId,
                ServiceId = m.ServiceId,
                RabId = m.RabId,
                FullNameEN = m.FullNameEN,
                RankName = m.RankName,
                CorpsName = m.CorpsName,
                TradeName = m.TradeName,
                MotherUnitName = m.MotherUnitName
            })
            .ToList();
    }
}
