using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.EmployeeInfo;
using rab.Models;

namespace Handler.EmployeeInfo;

public class GetEmployeeBriefProfileHandler : IRequestHandler<GetEmployeeBriefProfile, EmployeeBriefProfile?>
{
    private readonly Entity _db;

    public GetEmployeeBriefProfileHandler(Entity db) => _db = db;

    public async Task<EmployeeBriefProfile?> Handle(GetEmployeeBriefProfile request, CancellationToken cancellationToken)
    {
        if (_db.OrganizationScopeRestricted && !await _db.EmployeeInfo.AnyAsync(e => e.EmployeeID == request.EmployeeID, cancellationToken)) return null;
        return await _db.Database
            .SqlQuery<EmployeeBriefProfile>($"""
                SELECT
                    e.[EmployeeID],
                    e.[RABID]                   AS RabId,
                    e.[FullNameEN]              AS NameEN,
                    e.[FullNameBN]              AS NameBN,
                    cc_prefix.[CodeValueEN]     AS PrefixEN,
                    cc_prefix.[CodeValueBN]     AS PrefixBN,
                    cc_rank.[CodeValueEN]       AS RankEN,
                    cc_rank.[CodeValueBN]       AS RankBN,
                    cc_appt.[CodeValueEN]       AS AppointmentEN,
                    cc_appt.[CodeValueBN]       AS AppointmentBN,
                    p.[MobileNo],
                    p.[MobileNoOfficial],
                    COALESCE(mo_root.[OrgNameEN], mo_direct.[OrgNameEN]) AS MotherOrgEN,
                    COALESCE(mo_root.[OrgNameBN], mo_direct.[OrgNameBN]) AS MotherOrgBN
                FROM [dbo].[EmployeeInfo] e
                LEFT JOIN [dbo].[PersonalInfo] p
                    ON p.[EmployeeID] = e.[EmployeeID]
                LEFT JOIN [dbo].[MotherOrg] mo_direct
                    ON mo_direct.[OrgId] = e.[LastMotherUnit]
                LEFT JOIN [dbo].[MotherOrg] mo_root
                    ON mo_root.[OrgId] = mo_direct.[ParentOrg]
                LEFT JOIN [dbo].[CommonCode] cc_prefix
                    ON cc_prefix.[CodeId] = e.[Prefix]
                   AND cc_prefix.[CodeType] = N'Prefix'
                LEFT JOIN [dbo].[CommonCode] cc_rank
                    ON cc_rank.[CodeId] = e.[Rank]
                   AND cc_rank.[CodeType] = N'MotherOrgRank'
                LEFT JOIN [dbo].[CommonCode] cc_appt
                    ON cc_appt.[CodeId] = e.[Appointment]
                   AND cc_appt.[CodeType] = N'AppointmentCategory'
                WHERE e.[EmployeeID] = {request.EmployeeID}
            """)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
